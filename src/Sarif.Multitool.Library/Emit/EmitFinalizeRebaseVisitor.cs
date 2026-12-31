// Copyright (c) Microsoft. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace Microsoft.CodeAnalysis.Sarif.Multitool
{
    /// <summary>
    /// Rewrites absolute local file paths in a run into relative URIs plus portable, per-repository
    /// <c>uriBaseId</c>s derived from <c>versionControlProvenance</c>. Each artifact location is
    /// resolved against the run's input <c>originalUriBaseIds</c>, attributed to the owning
    /// repository by longest-prefix match on the mapped local root, and re-expressed relative to
    /// that repository's minted output base. The rebuilt <c>originalUriBaseIds</c> anchor each base
    /// at a portable root — a GitHub-compatible blob permalink (commit-pinned in the URL) or an Azure
    /// DevOps repository root (commit pinning carried by <c>versionControlProvenance.revisionId</c>),
    /// derived from the repositoryUri by <see cref="VcpPortableRoot"/> — so the finalized SARIF
    /// carries no machine-specific path. Each minted base also carries a <c>description</c> whose
    /// <c>text</c> is a SARIF embedded link (§3.11.6) whose anchor names the repository and
    /// abbreviated commit (<c>&lt;repo&gt;@&lt;short-sha&gt;</c>) and whose destination is a
    /// browsable root-at-revision URL, unless the input base already supplied a description.
    /// </summary>
    /// <remarks>
    /// One repository collapses to the bare <c>SRCROOT</c> base. Multiple repositories each receive
    /// <c>SRCROOT_&lt;REPO-LEAF&gt;</c>, disambiguated by an ordinal suffix on collision. A result URI
    /// that resolves to a local file path under no declared repository root fails finalize (it would
    /// leak); an unmatched URI under a portable scheme is inlined as an absolute reference.
    /// </remarks>
    internal sealed class EmitFinalizeRebaseVisitor : SarifRewritingVisitor
    {
        private static readonly char[] LeafTrimChars = Enumerable.Range(0, 0x21).Select(c => (char)c).ToArray();
        private const int MaxBaseChainDepth = 64;

        private readonly List<string> _errors = new List<string>();
        private readonly HashSet<string> _referencedBaseIds = new HashSet<string>(StringComparer.Ordinal);
        private readonly List<string> _leakUris = new List<string>();
        private readonly bool _repoless;

        public EmitFinalizeRebaseVisitor(bool repoless = false)
        {
            _repoless = repoless;
        }

        private List<RepoRoot> _plan;
        private IDictionary<string, ArtifactLocation> _inputBases;
        private Dictionary<string, string> _sourceToOutputBaseId;

        internal IReadOnlyList<string> Errors => _errors;

        internal bool Success => _errors.Count == 0;

        public override Run VisitRun(Run node)
        {
            if (node == null) { return null; }

            _plan = null;
            _inputBases = null;
            _sourceToOutputBaseId = null;
            _referencedBaseIds.Clear();
            _leakUris.Clear();

            if (_repoless)
            {
                return VisitRunRepoless(node);
            }

            if (!TryBuildPlan(node, out _plan))
            {
                // Planning recorded the failure(s); the run is left untouched so finalize fails
                // before any partial rewrite can ship a half-rebased payload.
                return node;
            }

            _sourceToOutputBaseId = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (RepoRoot root in _plan)
            {
                _sourceToOutputBaseId[root.SourceBaseId] = root.OutputBaseId;
            }

            // Resolve every artifact location against a private copy of the input bases so that
            // mutating live locations during the pass cannot corrupt resolution, then detach the
            // dictionary so the base traversal in the rewriting visitor does not touch the base
            // definitions (they are rebuilt from the plan below).
            _inputBases = SnapshotBases(node.OriginalUriBaseIds);
            node.OriginalUriBaseIds = null;

            Run rewritten = base.VisitRun(node);

            rewritten.OriginalUriBaseIds = BuildOutputBases(_plan);

            VerifyNoLeak(rewritten);

            return rewritten;
        }

        private Run VisitRunRepoless(Run node)
        {
            // --no-repo asserts the scan has no version control. A run that nonetheless declares
            // versionControlProvenance is a contradictory signal; refuse rather than silently drop
            // the provenance and ship a log that claims both.
            IList<VersionControlDetails> vcp = node.VersionControlProvenance;
            if (vcp != null && vcp.Count > 0)
            {
                _errors.Add("--no-repo was specified, but run.versionControlProvenance declares one or more repositories. Remove --no-repo to rebase artifact locations to portable, per-repository roots derived from versionControlProvenance, or remove the provenance to finalize as a repo-less scan.");
                return node;
            }

            if (!TryValidateNoBaseCycles(node.OriginalUriBaseIds, out string cycleError))
            {
                _errors.Add(cycleError);
                return node;
            }

            // Detach the base definitions so the rewriting pass visits only result/artifact
            // locations, not the base entries themselves (which still carry their transient local
            // file:// roots at this point). Locations are leak-checked but never rewritten — there
            // is no portable root to rebase onto — then the local roots are elided from the bases.
            IDictionary<string, ArtifactLocation> bases = node.OriginalUriBaseIds;
            node.OriginalUriBaseIds = null;

            foreach (ArtifactLocation al in bases?.Values ?? Enumerable.Empty<ArtifactLocation>())
            {
                if (al?.Uri != null && EscapesBase(al.Uri, trim: false)) { _leakUris.Add(al.Uri.OriginalString); }
            }

            Run rewritten = base.VisitRun(node);

            rewritten.OriginalUriBaseIds = ElideLocalBases(bases);

            VerifyNoLeak(rewritten);

            return rewritten;
        }

        private ArtifactLocation VisitArtifactLocationRepoless(ArtifactLocation node)
        {
            if (!string.IsNullOrEmpty(node.UriBaseId)) { _referencedBaseIds.Add(node.UriBaseId); }

            // A repo-less location must be expressed relative to a declared base. A rooted local
            // path (absolute file://, or a rooted relative shape) cannot be made portable without a
            // repository root, so it is a leak the final assertion rejects.
            if (node.Uri != null && (IsRootedLocalShape(node.Uri) || EscapesBase(node.Uri)))
            {
                _leakUris.Add(node.Uri.OriginalString);
            }

            return node;
        }

        // Drop the transient local file:// root from each originalUriBaseIds entry, keeping the base
        // symbol (and any description / parent chain) so locations remain &lt;BASE&gt;-relative and the
        // finalized log carries no machine-specific path.
        private static IDictionary<string, ArtifactLocation> ElideLocalBases(IDictionary<string, ArtifactLocation> bases)
        {
            if (bases == null) { return null; }

            foreach (KeyValuePair<string, ArtifactLocation> kv in bases)
            {
                ArtifactLocation al = kv.Value;
                if (al?.Uri != null && al.Uri.IsAbsoluteUri && al.Uri.Scheme == Uri.UriSchemeFile)
                {
                    al.Uri = null;
                }
            }

            return bases;
        }

        public override VersionControlDetails VisitVersionControlDetails(VersionControlDetails node)
        {
            // mappedTo records the local root, which the minted output base now represents; bind it
            // to that base directly rather than letting the generic rebase touch it.
            RepoRoot root = _plan?.FirstOrDefault(r => ReferenceEquals(r.Vcd, node));
            if (root != null)
            {
                node.MappedTo = new ArtifactLocation { UriBaseId = root.OutputBaseId };
                _referencedBaseIds.Add(root.OutputBaseId);
            }

            return node;
        }

        public override ArtifactLocation VisitArtifactLocation(ArtifactLocation node)
        {
            if (node == null)
            {
                return node;
            }

            if (_repoless)
            {
                return VisitArtifactLocationRepoless(node);
            }

            if (node.Uri == null)
            {
                // A base-only reference (the artifact is a repository root / directory). Its input
                // uriBaseId is being retired; remap it to the minted output base so it does not
                // dangle. An unmapped base id is recorded so the final assertion rejects it.
                if (!string.IsNullOrEmpty(node.UriBaseId))
                {
                    if (_sourceToOutputBaseId != null
                        && _sourceToOutputBaseId.TryGetValue(node.UriBaseId, out string outputBaseId))
                    {
                        node.UriBaseId = outputBaseId;
                        _referencedBaseIds.Add(outputBaseId);
                    }
                    else
                    {
                        _referencedBaseIds.Add(node.UriBaseId);
                    }
                }

                return node;
            }

            if (!node.TryReconstructAbsoluteUri(_inputBases, out Uri abs))
            {
                // A relative reference we cannot resolve through a declared base. A bare relative URI
                // ships as-is; a based or rooted local-path shape is a leak the final assertion will reject.
                if (!string.IsNullOrEmpty(node.UriBaseId))
                {
                    _referencedBaseIds.Add(node.UriBaseId);
                    _leakUris.Add(node.Uri.OriginalString);
                }
                else if (IsRootedLocalShape(node.Uri) || EscapesBase(node.Uri)) { _leakUris.Add(node.Uri.OriginalString); }
                return node;
            }

            RepoRoot owner = LongestPrefixOwner(abs);
            if (owner != null)
            {
                node.Uri = owner.LocalRoot.MakeRelativeUri(abs);
                node.UriBaseId = owner.OutputBaseId;
                _referencedBaseIds.Add(owner.OutputBaseId);
                return node;
            }

            if (abs.IsAbsoluteUri && abs.Scheme == Uri.UriSchemeFile)
            {
                _leakUris.Add(abs.OriginalString);
                return node;
            }

            // Already portable (https and friends): inline the absolute reference with no base so the
            // rebuilt originalUriBaseIds cannot leave it dangling.
            node.Uri = abs;
            node.UriBaseId = null;
            return node;
        }

        private bool TryBuildPlan(Run run, out List<RepoRoot> plan)
        {
            plan = null;

            IList<VersionControlDetails> vcp = run.VersionControlProvenance;
            if (vcp == null || vcp.Count == 0)
            {
                _errors.Add("emit-finalize requires run.versionControlProvenance to declare at least one repository, each carrying mappedTo, repositoryUri, and revisionId. For a scan with no version control (a local working copy, an unpacked container image, or a downloaded package), pass --no-repo to finalize as a repo-less, unpublishable scan.");
                return false;
            }

            if (!TryValidateNoBaseCycles(run.OriginalUriBaseIds, out string cycleError))
            {
                _errors.Add(cycleError);
                return false;
            }

            var roots = new List<RepoRoot>(vcp.Count);
            var seenLocalRoots = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

            for (int i = 0; i < vcp.Count; i++)
            {
                VersionControlDetails vcd = vcp[i];
                string where = string.Format(CultureInfo.InvariantCulture, "versionControlProvenance[{0}]", i);

                if (vcd == null)
                {
                    _errors.Add(string.Format(CultureInfo.InvariantCulture, "{0} must be a version-control-details object.", where));
                    return false;
                }

                if (vcd.MappedTo == null || string.IsNullOrEmpty(vcd.MappedTo.UriBaseId))
                {
                    _errors.Add(string.Format(
                        CultureInfo.InvariantCulture,
                        "{0}.mappedTo must declare a uriBaseId that binds the repository root to an originalUriBaseIds entry.{1} See rule SARIF2007 (ExpressPathsRelativeToRepoRoot).",
                        where,
                        DescribeMappedToBindingFix(run)));
                    return false;
                }

                if (vcd.MappedTo.Uri != null)
                {
                    _errors.Add(string.Format(CultureInfo.InvariantCulture, "{0}.mappedTo must carry only a uriBaseId; the repository root's local path is declared on the named originalUriBaseIds entry, not inline on mappedTo.", where));
                    return false;
                }

                if (vcd.RepositoryUri == null)
                {
                    _errors.Add(string.Format(CultureInfo.InvariantCulture, "{0}.repositoryUri is required so a portable root can be derived.", where));
                    return false;
                }

                if (string.IsNullOrEmpty(vcd.RevisionId))
                {
                    _errors.Add(string.Format(CultureInfo.InvariantCulture, "{0}.revisionId must be a non-empty commit identifier so a portable root can be derived.", where));
                    return false;
                }

                if (!TryResolveLocalRoot(run.OriginalUriBaseIds, vcd.MappedTo, out Uri localRoot)
                    || !localRoot.IsAbsoluteUri
                    || localRoot.Scheme != Uri.UriSchemeFile)
                {
                    _errors.Add(string.Format(
                        CultureInfo.InvariantCulture,
                        "{0}.mappedTo (uriBaseId '{1}') must resolve to an absolute local file:// path through originalUriBaseIds. For example, originalUriBaseIds['{1}'].uri = \"file:///path/to/checkout/\". emit-finalize resolves result regions and snippets against this on-disk checkout, then rebases the local prefix to a portable per-repository root derived from versionControlProvenance (repositoryUri + revisionId), so the local path is not retained in the finalized SARIF.",
                        where,
                        vcd.MappedTo.UriBaseId));
                    return false;
                }

                localRoot = EnsureTrailingSlash(localRoot);

                string localKey = localRoot.AbsoluteUri;
                if (seenLocalRoots.TryGetValue(localKey, out int previous))
                {
                    _errors.Add(string.Format(CultureInfo.InvariantCulture, "{0}.mappedTo resolves to the same local root as versionControlProvenance[{1}]; each repository must map to a distinct root.", where, previous));
                    return false;
                }

                seenLocalRoots[localKey] = i;

                if (!VcpPortableRoot.TryDerivePortableRoot(vcd.RepositoryUri, vcd.RevisionId, out Uri portableRoot, out Uri canonicalRepositoryUri, out string leaf, out Uri revisionWebUrl, out string deriveError))
                {
                    _errors.Add(string.Format(CultureInfo.InvariantCulture, "{0}: {1}", where, deriveError));
                    return false;
                }

                // Ship the canonical https identity so a normalized ssh/scp clone URL surfaces as its
                // https form in the finalized run. A credential-bearing repositoryUri is already
                // rejected upstream, so this only reshapes ssh/scp (or relative) inputs; a clean https
                // repositoryUri compares equal and is left byte-identical. Uri.Equals is not used
                // because it ignores userinfo and fragment.
                bool alreadyCanonical = vcd.RepositoryUri.IsAbsoluteUri
                    && string.Equals(vcd.RepositoryUri.AbsoluteUri, canonicalRepositoryUri.AbsoluteUri, StringComparison.Ordinal);

                if (!alreadyCanonical)
                {
                    vcd.RepositoryUri = canonicalRepositoryUri;
                }

                roots.Add(new RepoRoot
                {
                    Vcd = vcd,
                    SourceBaseId = vcd.MappedTo.UriBaseId,
                    LocalRoot = localRoot,
                    PortableRoot = portableRoot,
                    RevisionWebUrl = revisionWebUrl,
                    Leaf = leaf,
                });
            }

            AssignOutputBaseIds(roots);
            plan = roots;
            return true;
        }

        private static void AssignOutputBaseIds(List<RepoRoot> roots)
        {
            if (roots.Count == 1)
            {
                roots[0].OutputBaseId = EmitRunCommand.SourceRootBaseId;
                return;
            }

            var used = new HashSet<string>(StringComparer.Ordinal);
            foreach (RepoRoot root in roots)
            {
                string baseId = EmitRunCommand.SourceRootBaseId + "_" + UpperSnake(root.Leaf);
                string candidate = baseId;
                int n = 2;
                while (!used.Add(candidate))
                {
                    candidate = baseId + "_" + n.ToString(CultureInfo.InvariantCulture);
                    n++;
                }

                root.OutputBaseId = candidate;
            }
        }

        private RepoRoot LongestPrefixOwner(Uri abs)
        {
            RepoRoot best = null;
            int bestLength = -1;

            foreach (RepoRoot root in _plan)
            {
                if (root.LocalRoot.IsBaseOf(abs))
                {
                    int length = root.LocalRoot.AbsoluteUri.Length;
                    if (length > bestLength)
                    {
                        best = root;
                        bestLength = length;
                    }
                }
            }

            return best;
        }

        private IDictionary<string, ArtifactLocation> BuildOutputBases(List<RepoRoot> roots)
        {
            var bases = new Dictionary<string, ArtifactLocation>(StringComparer.Ordinal);
            foreach (RepoRoot root in roots)
            {
                ArtifactLocation baseEntry =
                    _inputBases != null
                    && _inputBases.TryGetValue(root.SourceBaseId, out ArtifactLocation source)
                    && source != null
                        ? source
                        : new ArtifactLocation();

                baseEntry.Uri = root.PortableRoot;
                baseEntry.UriBaseId = null;
                string shortRevision =
                    root.Vcd.RevisionId.Length > 7
                        ? root.Vcd.RevisionId.Substring(0, 7)
                        : root.Vcd.RevisionId;
                baseEntry.Description ??= new Message
                {
                    Text = string.Format(
                        CultureInfo.InvariantCulture,
                        "Source root mapped to [{0}@{1}]({2}).",
                        root.Leaf,
                        shortRevision,
                        root.RevisionWebUrl.AbsoluteUri),
                };
                bases[root.OutputBaseId] = baseEntry;
            }

            return bases;
        }

        private void VerifyNoLeak(Run run)
        {
            foreach (string baseId in _referencedBaseIds)
            {
                if (run.OriginalUriBaseIds == null || !run.OriginalUriBaseIds.ContainsKey(baseId))
                {
                    _errors.Add(string.Format(CultureInfo.InvariantCulture, "After rebasing, a location still references undefined uriBaseId '{0}'.", baseId));
                }
            }

            foreach (string leak in _leakUris)
            {
                _errors.Add(string.Format(CultureInfo.InvariantCulture, "Local file path '{0}' could not be attributed to a declared repository root; finalize will not ship a machine-specific path.", leak));
            }

            if (run.OriginalUriBaseIds != null)
            {
                foreach (KeyValuePair<string, ArtifactLocation> kv in run.OriginalUriBaseIds)
                {
                    if (kv.Value?.Uri != null && kv.Value.Uri.IsAbsoluteUri && kv.Value.Uri.Scheme == Uri.UriSchemeFile)
                    {
                        _errors.Add(string.Format(CultureInfo.InvariantCulture, "originalUriBaseIds['{0}'] still anchors at a local path '{1}'.", kv.Key, kv.Value.Uri.OriginalString));
                    }
                }
            }
        }

        private static IDictionary<string, ArtifactLocation> SnapshotBases(IDictionary<string, ArtifactLocation> bases)
        {
            var copy = new Dictionary<string, ArtifactLocation>(StringComparer.Ordinal);
            if (bases != null)
            {
                foreach (KeyValuePair<string, ArtifactLocation> kv in bases)
                {
                    copy[kv.Key] = kv.Value?.DeepClone();
                }
            }

            return copy;
        }

        private static bool TryValidateNoBaseCycles(IDictionary<string, ArtifactLocation> bases, out string error)
        {
            error = null;
            if (bases == null) { return true; }

            foreach (string startKey in bases.Keys)
            {
                var seen = new HashSet<string>(StringComparer.Ordinal);
                string key = startKey;
                int depth = 0;

                while (key != null)
                {
                    if (!seen.Add(key))
                    {
                        error = string.Format(CultureInfo.InvariantCulture, "originalUriBaseIds contains a cyclic uriBaseId chain involving '{0}'.", key);
                        return false;
                    }

                    if (++depth > MaxBaseChainDepth)
                    {
                        error = "originalUriBaseIds uriBaseId chain exceeds the maximum supported depth.";
                        return false;
                    }

                    if (!bases.TryGetValue(key, out ArtifactLocation al) || al == null) { break; }

                    key = al.UriBaseId;
                }
            }

            return true;
        }

        // Build the situational, instructive tail for the "mappedTo must declare a uriBaseId"
        // diagnostic: name the originalUriBaseIds binding the producer should use (the conventional
        // SRCROOT when present, otherwise whatever roots are declared), and show the fix shape.
        private static string DescribeMappedToBindingFix(Run run)
        {
            const string conventionalBaseId = "SRCROOT";
            IDictionary<string, ArtifactLocation> bases = run.OriginalUriBaseIds;

            if (bases != null && bases.ContainsKey(conventionalBaseId))
            {
                return string.Format(
                    CultureInfo.InvariantCulture,
                    " Your originalUriBaseIds already declares '{0}', so bind to it: \"mappedTo\": {{ \"uriBaseId\": \"{0}\" }}.",
                    conventionalBaseId);
            }

            if (bases != null && bases.Count > 0)
            {
                string declared = string.Join(", ", bases.Keys.Select(k => "'" + k + "'"));
                return string.Format(
                    CultureInfo.InvariantCulture,
                    " Your originalUriBaseIds declares {0}; set mappedTo.uriBaseId to the entry for the repository root (conventionally '{1}').",
                    declared,
                    conventionalBaseId);
            }

            return string.Format(
                CultureInfo.InvariantCulture,
                " Declare an originalUriBaseIds entry for the repository root (conventionally '{0}') and bind to it: \"mappedTo\": {{ \"uriBaseId\": \"{0}\" }}.",
                conventionalBaseId);
        }

        // mappedTo carries only a uriBaseId (enforced in TryBuildPlan); the repository's absolute
        // local root is the resolution of the matching originalUriBaseIds entry.
        private static bool TryResolveLocalRoot(IDictionary<string, ArtifactLocation> bases, ArtifactLocation mappedTo, out Uri localRoot)
        {
            localRoot = null;

            return bases != null
                && !string.IsNullOrEmpty(mappedTo.UriBaseId)
                && bases.TryGetValue(mappedTo.UriBaseId, out ArtifactLocation baseEntry)
                && baseEntry != null
                && baseEntry.TryReconstructAbsoluteUri(bases, out localRoot);
        }

        private static Uri EnsureTrailingSlash(Uri uri)
        {
            string text = uri.AbsoluteUri;
            return text.EndsWith("/", StringComparison.Ordinal)
                ? uri
                : new Uri(text + "/", UriKind.Absolute);
        }

        private static bool IsRootedLocalShape(Uri uri)
        {
            if (uri.IsAbsoluteUri)
            {
                return uri.Scheme == Uri.UriSchemeFile;
            }

            string text = uri.OriginalString ?? string.Empty;
            if (text.Length == 0) { return false; }

            if (text[0] == '/' || text[0] == '\\') { return true; }

            return text.Length >= 2 && text[1] == ':' && char.IsLetter(text[0]);
        }

        // A relative reference whose '..' segments climb above its base would point outside it.
        // The query is kept because the .NET file reader appends it to the path. Uri trims trailing
        // spaces and controls; leading ones stay in the path because the leaf is appended to its
        // parent before parsing. Base definitions get a trailing '/' first, so they are not trimmed.
        private static bool EscapesBase(Uri uri, bool trim = true)
        {
            if (uri.IsAbsoluteUri) { return false; }

            string text = uri.OriginalString ?? string.Empty;
            if (trim) { text = text.TrimEnd(LeafTrimChars); }
            int end = text.IndexOf('#');
            if (end >= 0) { text = text.Substring(0, end); }

            int depth = 0;
            foreach (string segment in Uri.UnescapeDataString(text).Replace('\\', '/').Split('/'))
            {
                if (segment == "..")
                {
                    if (--depth < 0) { return true; }
                }
                else if (segment.Length > 0 && segment != ".")
                {
                    depth++;
                }
            }

            return false;
        }

        private static string UpperSnake(string value)
        {
            var sb = new StringBuilder(value.Length);
            bool lastUnderscore = false;

            foreach (char c in value)
            {
                if (char.IsLetterOrDigit(c))
                {
                    sb.Append(char.ToUpperInvariant(c));
                    lastUnderscore = false;
                }
                else if (!lastUnderscore && sb.Length > 0)
                {
                    sb.Append('_');
                    lastUnderscore = true;
                }
            }

            string result = sb.ToString().TrimEnd('_');
            return result.Length == 0 ? "REPO" : result;
        }

        private sealed class RepoRoot
        {
            public VersionControlDetails Vcd { get; set; }

            public string SourceBaseId { get; set; }

            public Uri LocalRoot { get; set; }

            public Uri PortableRoot { get; set; }

            public Uri RevisionWebUrl { get; set; }

            public string Leaf { get; set; }

            public string OutputBaseId { get; set; }
        }
    }
}
