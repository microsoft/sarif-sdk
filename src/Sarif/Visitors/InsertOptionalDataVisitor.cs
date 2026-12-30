// Copyright (c) Microsoft. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace Microsoft.CodeAnalysis.Sarif.Visitors
{
    public class InsertOptionalDataVisitor(
        OptionallyEmittedData dataToInsert,
        FileRegionsCache fileRegionsCache,
        IDictionary<string, ArtifactLocation> originalUriBaseIds = null,
        IFileSystem fileSystem = null,
        GitHelper.ProcessRunner processRunner = null,
        IEnumerable<string> insertProperties = null) : SarifRewritingVisitor
    {
        private static readonly Regex versionControlPropertiesRegex =
            new Regex(@"(?i)runs\[(?<run>\d?)\]\.invocations\[(?<invocation>\d?)\].versionControlProvenance.properties.(?<property>[a-zA-Z]+)=(?<value>.*)", RegexOptions.Compiled);

        private readonly IFileSystem _fileSystem = fileSystem ?? FileSystem.Instance;
        private Run _run;
        private HashSet<Uri> _repoRootUris;
        private GitHelper _gitHelper = new GitHelper();

        private int _ruleIndex = -1;
        private readonly IEnumerable<string> _insertProperties = insertProperties ?? new List<string>();
        private readonly Dictionary<string, Dictionary<int, string>> _rollingHashesByPath = new Dictionary<string, Dictionary<int, string>>();

        private const string Name = nameof(Name);
        private const string Email = nameof(Email);
        private const string CommitSha = nameof(CommitSha);

        public InsertOptionalDataVisitor(OptionallyEmittedData dataToInsert,
                                         FileRegionsCache fileRegionsCache,
                                         Run run,
                                         IEnumerable<string> insertProperties)
            : this(dataToInsert,
                   originalUriBaseIds: run?.OriginalUriBaseIds,
                   insertProperties: insertProperties,
                   fileRegionsCache: fileRegionsCache)
        {
            _run = run ?? throw new ArgumentNullException(nameof(run));
        }

        public FileRegionsCache FileRegionsCache { get; set; } = fileRegionsCache;

        public override Run VisitRun(Run node)
        {
            _run = node;
            _gitHelper = new GitHelper(_fileSystem, processRunner);
            _repoRootUris = new HashSet<Uri>();
            _rollingHashesByPath.Clear();

            if (originalUriBaseIds != null)
            {
                _run.OriginalUriBaseIds ??= new Dictionary<string, ArtifactLocation>();

                foreach (string key in originalUriBaseIds.Keys)
                {
                    _run.OriginalUriBaseIds[key] = originalUriBaseIds[key];
                }
            }

            if (node == null) { return null; }

            bool scrapeFileReferences = dataToInsert.HasFlag(OptionallyEmittedData.Hashes) ||
                                        dataToInsert.HasFlag(OptionallyEmittedData.TextFiles) ||
                                        dataToInsert.HasFlag(OptionallyEmittedData.BinaryFiles);

            if (scrapeFileReferences)
            {
                var visitor = new AddFileReferencesVisitor();
                visitor.VisitRun(node);
            }

            Run visited = base.VisitRun(node);

            // After all the ArtifactLocations have been visited,
            if (_run.VersionControlProvenance == null && dataToInsert.HasFlag(OptionallyEmittedData.VersionControlDetails))
            {
                _run.VersionControlProvenance = CreateVersionControlProvenance();
            }

            return visited;
        }

        public override PhysicalLocation VisitPhysicalLocation(PhysicalLocation node)
        {
            if (node.Region == null || node.Region.IsBinaryRegion)
            {
                goto Exit;
            }

            bool insertRegionSnippets = dataToInsert.HasFlag(OptionallyEmittedData.RegionSnippets);
            bool overwriteExistingData = dataToInsert.HasFlag(OptionallyEmittedData.OverwriteExistingData);
            bool insertContextCodeSnippets = dataToInsert.HasFlag(OptionallyEmittedData.ContextRegionSnippets);
            bool populateRegionProperties = dataToInsert.HasFlag(OptionallyEmittedData.ComprehensiveRegionProperties);

            if (insertRegionSnippets || populateRegionProperties || insertContextCodeSnippets)
            {
                Uri resolvedUri = GetResolvedArtifactLocationUri(node.ArtifactLocation);
                if (resolvedUri == null)
                {
                    goto Exit;
                }

                Region expandedRegion = FileRegionsCache.PopulateTextRegionProperties(node.Region, resolvedUri, populateSnippet: insertRegionSnippets, fileText: null, overwriteExistingData: overwriteExistingData);

                ArtifactContent originalSnippet = node.Region.Snippet;

                if (populateRegionProperties)
                {
                    node.Region = expandedRegion;
                }

                node.Region.Snippet = originalSnippet == null || overwriteExistingData
                    ? expandedRegion.Snippet
                    : originalSnippet;

                if (insertContextCodeSnippets && (node.ContextRegion == null || overwriteExistingData))
                {
                    node.ContextRegion = FileRegionsCache.ConstructMultilineContextSnippet(expandedRegion, resolvedUri);
                }
            }

        Exit:
            return base.VisitPhysicalLocation(node);
        }

        public override Artifact VisitArtifact(Artifact node)
        {
            ArtifactLocation fileLocation = node.Location;
            if (fileLocation != null)
            {
                bool workToDo = false;
                bool overwriteExistingData = dataToInsert.HasFlag(OptionallyEmittedData.OverwriteExistingData);

                workToDo |= (node.Hashes == null || overwriteExistingData) && dataToInsert.HasFlag(OptionallyEmittedData.Hashes);
                workToDo |= (node.Contents?.Text == null || overwriteExistingData) && dataToInsert.HasFlag(OptionallyEmittedData.TextFiles);
                workToDo |= (node.Contents?.Binary == null || overwriteExistingData) && dataToInsert.HasFlag(OptionallyEmittedData.BinaryFiles);

                if (workToDo)
                {
                    if (fileLocation.TryReconstructAbsoluteUri(_run.OriginalUriBaseIds, out Uri uri))
                    {
                        Encoding encoding = null;

                        string encodingText = node.Encoding ?? _run.DefaultEncoding;

                        if (!string.IsNullOrWhiteSpace(encodingText))
                        {
                            try
                            {
                                encoding = Encoding.GetEncoding(encodingText);
                            }
                            catch (ArgumentException) { }
                        }

                        int length = node.Length;

                        HashData hashData = null;
                        if (FileRegionsCache != null && dataToInsert.HasFlag(OptionallyEmittedData.Hashes))
                        {
                            hashData = FileRegionsCache.GetHashData(uri);
                        }

                        node = Artifact.Create(uri,
                                               dataToInsert,
                                               encoding: encoding,
                                               hashData: hashData,
                                               fileSystem: _fileSystem,
                                               hashAlgorithms: FileRegionsCache?.HashAlgorithms ?? HashAlgorithms.Default);
                        node.Length = length;
                        fileLocation.Index = -1;
                        node.Location = fileLocation;
                    }
                }
            }

            return base.VisitArtifact(node);
        }

        public override ArtifactLocation VisitArtifactLocation(ArtifactLocation node)
        {
            if (dataToInsert.HasFlag(OptionallyEmittedData.VersionControlDetails))
            {
                node = ExpressRelativeToRepoRoot(node);
            }

            return base.VisitArtifactLocation(node);
        }

        public override Result VisitResult(Result node)
        {
            _ruleIndex = node.RuleIndex;
            node = base.VisitResult(node);
            _ruleIndex = -1;

            if (node.Guid == null && dataToInsert.HasFlag(OptionallyEmittedData.Guids))
            {
                node.Guid = Guid.NewGuid();
            }

            if (dataToInsert.HasFlag(OptionallyEmittedData.GitBlameInformation))
            {
                // add git blame information to the result
                string filePath = GetFilePath(node.Locations[0].PhysicalLocation.ArtifactLocation);

                if (filePath != null)
                {
                    IEnumerable<IBlameHunk> blameHunks = SarifTransformerUtilities.ParseBlameInformation(
                                                                                        _gitHelper.GetBlame(filePath));

                    Region region = node.Locations[0].PhysicalLocation.Region;
                    if (region != null)
                    {
                        foreach (IBlameHunk blameHunk in blameHunks)
                        {
                            if (!blameHunk.ContainsLine(region.StartLine))
                            {
                                continue;
                            }
                            node.SetProperty(CommitSha, blameHunk.CommitSha);
                            node.SetProperty(Email, blameHunk.Email);
                            node.SetProperty(Name, blameHunk.Name);
                            break;
                        }
                    }
                }
            }

            if (dataToInsert.HasFlag(OptionallyEmittedData.ContextRegionSnippetPartialFingerprints) &&
                (node.PartialFingerprints == null ||
                 !node.PartialFingerprints.ContainsKey(ContextRegionHash) ||
                 dataToInsert.HasFlag(OptionallyEmittedData.OverwriteExistingData)))
            {
                Location primaryLocation = node.Locations?.FirstOrDefault();
                if (primaryLocation != null)
                {
                    PhysicalLocation physicalLocation = primaryLocation.PhysicalLocation;
                    Uri resolvedUri = GetResolvedArtifactLocationUri(physicalLocation.ArtifactLocation);

                    ArtifactContent contextRegionSnippet = physicalLocation.ContextRegion?.Snippet;

                    if (contextRegionSnippet == null && resolvedUri != null)
                    {
                        Region expandedRegion =
                            FileRegionsCache.PopulateTextRegionProperties(physicalLocation.Region, resolvedUri, populateSnippet: false, fileText: null, overwriteExistingData: dataToInsert.HasFlag(OptionallyEmittedData.OverwriteExistingData));
                        contextRegionSnippet = FileRegionsCache.ConstructMultilineContextSnippet(expandedRegion, resolvedUri)?.Snippet;
                    }

                    if (contextRegionSnippet?.Text != null)
                    {
                        string contextRegionHash = HashUtilities.ComputeStringSha256Hash(contextRegionSnippet.Text);

                        node.PartialFingerprints ??= new Dictionary<string, string>();

                        SarifUtilities.AddOrUpdateDictionaryEntry(node.PartialFingerprints, ContextRegionHash, contextRegionHash);
                    }
                }
            }

            if (dataToInsert.HasFlag(OptionallyEmittedData.RollingHashPartialFingerprints) &&
                (node.PartialFingerprints == null ||
                 !node.PartialFingerprints.ContainsKey(PrimaryLocationLineHash) ||
                 dataToInsert.HasFlag(OptionallyEmittedData.OverwriteExistingData)))
            {
                Location primaryLocation = node.Locations?.FirstOrDefault();
                PhysicalLocation physicalLocation = primaryLocation?.PhysicalLocation;

                if (physicalLocation?.ArtifactLocation != null)
                {
                    // The fingerprint anchors to the primary location's startLine. A result with
                    // no region line pertains to the whole file and is fingerprinted from line 1,
                    // matching the reference implementation (github/codeql-action fingerprints.ts).
                    int startLine = physicalLocation.Region?.StartLine ?? 0;
                    if (startLine <= 0) { startLine = 1; }

                    Uri resolvedUri = GetResolvedArtifactLocationUri(physicalLocation.ArtifactLocation);

                    if (resolvedUri != null && resolvedUri.IsAbsoluteUri)
                    {
                        Dictionary<int, string> lineHashes = GetRollingHashes(resolvedUri);

                        if (lineHashes != null && lineHashes.TryGetValue(startLine, out string lineHash))
                        {
                            node.PartialFingerprints ??= new Dictionary<string, string>();

                            SarifUtilities.AddOrUpdateDictionaryEntry(node.PartialFingerprints, PrimaryLocationLineHash, lineHash);
                        }
                    }
                }
            }

            return node;
        }

        public override Message VisitMessage(Message message)
        {
            if ((message.Text == null || dataToInsert.HasFlag(OptionallyEmittedData.OverwriteExistingData)) &&
                dataToInsert.HasFlag(OptionallyEmittedData.FlattenedMessages))
            {
                message.Flatten(_ruleIndex, _run);
            }
            return base.VisitMessage(message);
        }

        private List<VersionControlDetails> CreateVersionControlProvenance()
        {
            var matches = new List<Match>();
            var versionControlProvenance = new List<VersionControlDetails>();

            foreach (string property in _insertProperties)
            {
                Match match = versionControlPropertiesRegex.Match(property);
                if (match.Success)
                {
                    matches.Add(match);
                }
            }

            foreach (Uri repoRootUri in _repoRootUris)
            {
                string repoRootPath = repoRootUri.LocalPath;
                Uri repoRemoteUri = _gitHelper.GetRemoteUri(repoRootPath);
                if (repoRemoteUri != null)
                {
                    var versionControlDetail = new VersionControlDetails
                    {
                        RepositoryUri = repoRemoteUri,
                        RevisionId = _gitHelper.GetCurrentCommit(repoRootPath),
                        Branch = _gitHelper.GetCurrentBranch(repoRootPath),
                        MappedTo = new ArtifactLocation { Uri = repoRootUri }
                    };

                    foreach (Match match in matches)
                    {
                        versionControlDetail.SetProperty(match.Groups["property"].Value, match.Groups["value"].Value);
                    }

                    versionControlProvenance.Add(versionControlDetail);
                }
            }

            return versionControlProvenance;
        }

        private ArtifactLocation ExpressRelativeToRepoRoot(ArtifactLocation node)
        {
            Uri uri = node.Uri;
            if (uri == null && node.Index >= 0 && _run.Artifacts?.Count > node.Index)
            {
                uri = _run.Artifacts[node.Index].Location.Uri;
            }

            if (uri != null && uri.IsAbsoluteUri && uri.IsFile)
            {
                string repoRootPath = _gitHelper.GetRepositoryRoot(uri.LocalPath);
                if (repoRootPath != null)
                {
                    var repoRootUri = new Uri(repoRootPath + @"\", UriKind.Absolute);

                    _repoRootUris ??= new HashSet<Uri>();
                    _repoRootUris.Add(repoRootUri);

                    Uri relativeUri = repoRootUri.MakeRelativeUri(uri);
                    if (!string.IsNullOrEmpty(relativeUri.OriginalString))
                    {
                        node.Uri = relativeUri;
                        node.UriBaseId = GetUriBaseIdForRepoRoot(repoRootUri);
                    }
                }
            }

            return node;
        }

        private string GetUriBaseIdForRepoRoot(Uri repoRootUri)
        {
            // Is there already an entry in OriginalUriBaseIds for this repo?
            if (_run.OriginalUriBaseIds != null)
            {
                foreach (KeyValuePair<string, ArtifactLocation> pair in _run.OriginalUriBaseIds)
                {
                    if (pair.Value.Uri == repoRootUri)
                    {
                        // Yes, so return it.
                        return pair.Key;
                    }
                }
            }

            // No, so add one.
            _run.OriginalUriBaseIds ??= new Dictionary<string, ArtifactLocation>();

            string uriBaseId = GetNextRepoRootUriBaseId();
            _run.OriginalUriBaseIds.Add(
                uriBaseId,
                new ArtifactLocation
                {
                    Uri = repoRootUri
                });

            return uriBaseId;
        }

        private string GetNextRepoRootUriBaseId()
        {
            ICollection<string> originalUriBaseIdSymbols = _run.OriginalUriBaseIds.Keys;

            for (int i = 0; ; i++)
            {
                string uriBaseId = GetUriBaseId(i);
                if (!originalUriBaseIdSymbols.Contains(uriBaseId))
                {
                    return uriBaseId;
                }
            }
        }

        private string GetFilePath(ArtifactLocation node)
        {
            Uri uri = GetResolvedArtifactLocationUri(node);
            return uri != null && uri.IsAbsoluteUri && uri.IsFile ? uri.GetFilePath() : null;
        }

        private Uri GetResolvedArtifactLocationUri(ArtifactLocation artifactLocation)
        {
            if (artifactLocation.Uri == null && artifactLocation.Index >= 0)
            {
                // Uri is not stored at result level, but we have an index to go look in run.Artifacts
                // we must pick the ArtifactLocation details from run.artifacts array
                Artifact artifactFromRun = _run.Artifacts[artifactLocation.Index];
                artifactLocation = artifactFromRun.Location;
            }

            // If we can resolve a file location to a newly constructed
            // absolute URI, we will prefer that. A based location that
            // cannot be resolved must not fall back to a CWD-relative read.
            if (!artifactLocation.TryReconstructAbsoluteUri(_run.OriginalUriBaseIds, out Uri resolvedUri))
            {
                resolvedUri = string.IsNullOrEmpty(artifactLocation.UriBaseId) ? artifactLocation.Uri : null;
            }

            return resolvedUri;
        }

        // Computes the CodeQL rolling line hashes for the file at the supplied URI, memoizing the
        // result per file so a file shared by many results is read and hashed only once per run.
        private Dictionary<int, string> GetRollingHashes(Uri resolvedUri)
        {
            string path = resolvedUri.GetFilePath();

            if (!_rollingHashesByPath.TryGetValue(path, out Dictionary<int, string> lineHashes))
            {
                string fileText = FileRegionsCache?.GetText(resolvedUri);
                lineHashes = fileText != null ? HashUtilities.RollingHash(fileText) : null;
                _rollingHashesByPath[path] = lineHashes;
            }

            return lineHashes;
        }

        private const string RepoRootUriBaseIdStem = "REPO_ROOT";
        public const string ContextRegionHash = "contextRegionHash/v1";

        // The partial fingerprint key that GitHub code scanning (GHAS) and GitHub Advanced Security
        // for Azure DevOps (GHAzDO) consume for result matching. The name is fixed by those
        // consumers and must not carry a version suffix.
        public const string PrimaryLocationLineHash = "primaryLocationLineHash";

        // When there is only one repo root (the usual case), the uriBaseId is "REPO_ROOT" (unless
        // that symbol is already in use in originalUriBaseIds. The second and subsequent uriBaseIds
        // are REPO_ROOT_2, _3, etc. (again, skipping over any that are in use). We never assign
        // REPO_ROOT_1 (although of course it might exist in originalUriBaseIds).
        internal static string GetUriBaseId(int i)
            => i == 0
            ? RepoRootUriBaseIdStem
            : $"{RepoRootUriBaseIdStem}_{i + 1}";
    }
}
