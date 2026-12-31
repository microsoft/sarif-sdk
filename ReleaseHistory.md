# SARIF Package Release History (SDK, Driver, Converters, and Multitool)

Each release entry below is prefixed with one of:

- `DEP` => Update dependency.
- `BRK` => General breaking change.
- `BUG` => General bug fix.
- `NEW` => New feature.
- `PRF` => Performance work.
- `FUN` => Fundamentals clean-up or other work.

`BRK` entries lead each section. Older sections may predate this convention.

Entries are terse by design: one line per change, present-tense behavior, complete but only essential data. No issue/PR archaeology or narrative — that history lives in the engineering system.

## **UNRELEASED**
* BUG: `ArtifactLocation.TryReconstructAbsoluteUri` and npm `tryReconstructAbsoluteUri` keep every `uriBaseId` hop within its base and stop on cycles; `InsertOptionalDataVisitor` skips reads for unresolved based locations and `emit-finalize` rejects `../` escapes.
* BUG: `SarifLogger` creates an `Invocation` only when `run.Invocations` is null or empty and applies `invocationTokensToRedact` to every invocation.
* BUG: `merge` keeps runs from distinct tools separate when their concatenated driver name and version fields match (e.g. `Scan` `12.0` and `Scan1` `2.0`).
* BUG: Converter plugin loading catches `ReflectionTypeLoadException` and reports its loader exceptions in the thrown `ArgumentException`, preserving the original exception as `InnerException`.

## **v5.10.0** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/v5.10.0) | [Driver](https://www.nuget.org/packages/Sarif.Driver/v5.10.0) | [Converters](https://www.nuget.org/packages/Sarif.Converters/v5.10.0) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/v5.10.0) | [Multitool Library](https://www.nuget.org/packages/Sarif.Multitool.Library/v5.10.0)
* BRK: `@microsoft/sarif` and `@microsoft/sarif-multitool-ts` require Node.js 22 or later.
* BRK: `Sarif.Multitool` targets .NET 10 instead of .NET 8; .NET tool users must install the .NET 10 runtime.
* BRK: `Sarif.Driver`, `Sarif.Multitool.Library`, `Sarif.WorkItems`, and `Microsoft.WorkItems` replace their `net461` assets with `net462`; consumers of those assets must target .NET Framework 4.6.2 or later.
* BUG: `SarifJson.Deserialize` accepts leading JSON comments without treating the document root as additional content.
* NEW: `Sarif.Sdk`, `Sarif.Converters`, `Sarif.Driver`, `Sarif.Multitool.Library`, `Sarif.WorkItems`, `Microsoft.WorkItems`, and `Sarif.Multitool` add `net472` targets.
* PRF: `SarifJson` reuses one cached contract resolver instead of rebuilding SARIF type contracts on every `Serialize`/`Deserialize` call.

## **v5.9.0** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/v5.9.0) | [Driver](https://www.nuget.org/packages/Sarif.Driver/v5.9.0) | [Converters](https://www.nuget.org/packages/Sarif.Converters/v5.9.0) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/v5.9.0) | [Multitool Library](https://www.nuget.org/packages/Sarif.Multitool.Library/v5.9.0)
* NEW: `SarifJson` and `ResultLogWriter` expose SARIF serialization, errors, prerelease conversion, and streaming without requiring callers to reference Newtonsoft.Json types.
* BUG: `GHAzDO1016.ProvideRequiredLocationProperties` and `GH1016.ProvideRequiredLocationProperties` report locations missing `physicalLocation` during validation.
* BUG: `GHAzDO1017.ProvideRequiredPhysicalLocationProperties` enforces required `artifactLocation` and `region` properties and region consistency checks.
* BUG: `ValidateCommand` loads the built-in SARIF schema when called through a derived command.
* DEP: `@microsoft/sarif-multitool-ts` uses `fast-uri` 3.1.9.

## **v5.8.0** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/v5.8.0) | [Driver](https://www.nuget.org/packages/Sarif.Driver/v5.8.0) | [Converters](https://www.nuget.org/packages/Sarif.Converters/v5.8.0) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/v5.8.0) | [Multitool Library](https://www.nuget.org/packages/Sarif.Multitool.Library/v5.8.0)
* NEW: `GHAzDO1021.ProvideValidVersionControlProvenance` rejects a blank primary branch or revision and the 40-character all-zero Git revision sentinel.
* BUG: `MultithreadedAnalyzeCommandBase.Run` and `RunAsync` return on timeout without disposing resources still used by unfinished analysis.
* BUG: `HashUtilities.ComputeHashes` omits hashes for unsupported file paths so scan-exception notifications can be logged.
* BUG: `SarifLogger` emits hashes supplied by base-less in-memory scan targets without reading a same-named file from the working directory.
* BUG: `SarifLogger` resolves `uriBaseId` before hashing result artifacts and omits hashes when their relative locations cannot be resolved.
* BUG: `analyze --post-uri` reports the endpoint health-check status and response body or exception when validation fails.

## **v5.7.0** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/v5.7.0) | [Driver](https://www.nuget.org/packages/Sarif.Driver/v5.7.0) | [Converters](https://www.nuget.org/packages/Sarif.Converters/v5.7.0) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/v5.7.0) | [Multitool Library](https://www.nuget.org/packages/Sarif.Multitool.Library/v5.7.0)
* BUG: Recursive archive analysis hashes result-producing and denied entries from their extracted content and preserves archive-entry URIs in SARIF output.
* BUG: `emit-finalize --no-cwe-enrichment` now resolves `name` from the embedded MITRE taxonomy unconditionally, so a CWE-as-rule-id descriptor stays spec-valid and GHAzDO-publishable even with the flag set; the TypeScript port gained the equivalent floor.

## **v5.6.0** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/v5.6.0) | [Driver](https://www.nuget.org/packages/Sarif.Driver/v5.6.0) | [Converters](https://www.nuget.org/packages/Sarif.Converters/v5.6.0) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/v5.6.0) | [Multitool Library](https://www.nuget.org/packages/Sarif.Multitool.Library/v5.6.0)
* BUG: `ArtifactLocation.TryReconstructAbsoluteUri` returns false (leaving `resolvedUri` null) when a relative `uri`'s `../` segments escape the `originalUriBaseIds` base it resolves through, so enrichment no longer reads files outside a declared base.
* BUG: `MultithreadedAnalyzeCommandBase` merges per-target `RuntimeErrors` into the global context under a lock, so concurrent scan workers no longer lose each other's flags.
* NEW: `MultithreadedAnalyzeCommandBase.RunAsync` analyzes without blocking the caller, dispatching to new async virtuals that hold the work; `Run` keeps its signature and dispatches to their synchronous counterparts, so existing subclasses are unaffected.

## **v5.5.0** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/v5.5.0) | [Driver](https://www.nuget.org/packages/Sarif.Driver/v5.5.0) | [Converters](https://www.nuget.org/packages/Sarif.Converters/v5.5.0) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/v5.5.0) | [Multitool Library](https://www.nuget.org/packages/Sarif.Multitool.Library/v5.5.0)
* BUG: `@microsoft/sarif`'s `FileRegionsCache.constructMultilineContextSnippet` omits `contextRegion` when the region meets the 512-char cap or the window is not a proper superset of `region`, so long lines no longer emit SARIF that `SARIF1008.PhysicalLocationPropertiesMustBeConsistent` rejects.
* NEW: `@microsoft/sarif-multitool-ts` `emit-run`/`emit-finalize` accept `--authorized-hosts ghe:<host>` (or `SARIF_AUTHORIZED_HOSTS`), so a caller-attested self-hosted GitHub Enterprise Server derives a github.com-style portable root instead of hard-failing; unattested hosts stay rejected.

## **v5.4.3** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/v5.4.3) | [Driver](https://www.nuget.org/packages/Sarif.Driver/v5.4.3) | [Converters](https://www.nuget.org/packages/Sarif.Converters/v5.4.3) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/v5.4.3) | [Multitool Library](https://www.nuget.org/packages/Sarif.Multitool.Library/v5.4.3)
* BUG: `GHAzDO1019.ProvidePipelineProperties`, the `emit-run` pipeline-context producer, and the `ai-sarif-log.schema.json` build contract accept `-1` as the buildDefinitionId sentinel for runs with no saved definition, still rejecting `0` and other negatives.
* BUG: `SarifLogger` indexes only extension `toolComponent`s that declare the optional `guid` (SARIF §3.19.6), instead of throwing when one is absent.

## **v5.4.2** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/v5.4.2) | [Driver](https://www.nuget.org/packages/Sarif.Driver/v5.4.2) | [Converters](https://www.nuget.org/packages/Sarif.Converters/v5.4.2) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/v5.4.2) | [Multitool Library](https://www.nuget.org/packages/Sarif.Multitool.Library/v5.4.2)
* BUG: `SARIF2012.ProvideRuleProperties` exempts `NOVEL-` rules from the missing-`helpUri` note; a novel finding has no catalog topic to cite.
* BUG: `emit-invocations` stops stamping a receipt-time `endTimeUtc` default and rejects any `startTimeUtc`, `endTimeUtc`, or notification `timeUtc` more than five minutes past the emit clock.
* BUG: `AI1003.ProvideRequiredRegionProperties` accepts a `region` expressed as char-offset or byte-offset (SARIF §3.30), matching `SARIF2017.ProvideRequiredRegionProperties`, instead of faulting any region that lacks `startLine`.

## **v5.4.1** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/v5.4.1) | [Driver](https://www.nuget.org/packages/Sarif.Driver/v5.4.1) | [Converters](https://www.nuget.org/packages/Sarif.Converters/v5.4.1) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/v5.4.1) | [Multitool Library](https://www.nuget.org/packages/Sarif.Multitool.Library/v5.4.1)
* BUG: `AI1004.ProvideVersionControlProvenance` and the `ai-sarif-log.schema.json` whole-log contract exempt a run stamped `properties.unpublishable` (finalized `--no-repo`), so `emit-finalize --no-repo --validate` no longer faults the provenance it omits.
* BUG: `emit-finalize --validate` writes a structured verdict receipt (`conforms`, counts, `reportPath`, full `errors`) to stdout always, a capped summary to stderr on failure, and full findings to `<output>.validate-report.sarif`; .NET and `@microsoft/sarif-multitool-ts` channel identically.
* BUG: `get-skill` registers the `publish-to-ghas` skill, which shipped in the repository but was absent from the catalog; `get-skill --list` now enumerates it and `get-skill publish-to-ghas` resolves it.
* NEW: `emit-finalize --no-repo` in `@microsoft/sarif-multitool-ts` finalizes a repo-less scan, eliding transient local roots and stamping `properties.unpublishable`, matching the .NET switch.
* NEW: `@microsoft/sarif-multitool-ts` ships `CweCategories.json` and exports `getCweCategories`, `isCweCategory`, and `getCweCategoryName`, mirroring the .NET `CweCategories` helper so a consumer can recognize a CWE Category id (e.g. `CWE-16`) that is never a valid `result.ruleId` mapping target.

## **v5.4.0** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/v5.4.0) | [Driver](https://www.nuget.org/packages/Sarif.Driver/v5.4.0) | [Converters](https://www.nuget.org/packages/Sarif.Converters/v5.4.0) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/v5.4.0) | [Multitool Library](https://www.nuget.org/packages/Sarif.Multitool.Library/v5.4.0)
* BRK: Bundled schema files are renamed from the `2.1.0-rtm.6` prerelease name to finalized `sarif-2.1.0.json` and `sarif-external-property-file-2.1.0.json`; `VersionConstants.SchemaVersionAsPublishedToSchemaStoreOrg` is now `2.1.0`.
* NEW: `emit-finalize --validate` in `@microsoft/sarif-multitool-ts` validates the finalized SARIF against `ai-sarif-log.schema.json` and exits non-zero when the log does not conform.
* BUG: `ArtifactRoles` adds the spec-valid `ConversionSource`, `ExternalPropertyFile`, and `RepositoryRoot` values, which the schema previously omitted and rejected on round-trip.
* BUG: `SARIF1011.ReferenceFinalSchema` recognizes finalized `sarif-2.1.0.json` as the final schema and flags a `$schema` that still references the `2.1.0-rtm.6` prerelease.
* BUG: `FileRegionsCache.ConstructMultilineContextSnippet` omits `contextRegion` unless it is a proper superset of `region`, so enriched multi-line regions no longer emit SARIF that `SARIF1008.PhysicalLocationPropertiesMustBeConsistent` rejects.

## **v5.3.1** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/v5.3.1) | [Driver](https://www.nuget.org/packages/Sarif.Driver/v5.3.1) | [Converters](https://www.nuget.org/packages/Sarif.Converters/v5.3.1) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/v5.3.1) | [Multitool Library](https://www.nuget.org/packages/Sarif.Multitool.Library/v5.3.1)
* BRK: `get-schema emit-finalize`'s schema is renamed `ai-log.schema.json` → `ai-sarif-log.schema.json`; update any direct `schemas/ai-log.schema.json` import or `$id` reference.
* BUG: `get-schema emit-finalize` in `@microsoft/sarif-multitool-ts` serves `ai-sarif-log.schema.json`.

## **v5.3.0** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/v5.3.0) | [Driver](https://www.nuget.org/packages/Sarif.Driver/v5.3.0) | [Converters](https://www.nuget.org/packages/Sarif.Converters/v5.3.0) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/v5.3.0) | [Multitool Library](https://www.nuget.org/packages/Sarif.Multitool.Library/v5.3.0)
* NEW: `emit-finalize --inputs a.wip.jsonl b.wip.jsonl ...` replays multiple staged event logs into one order-preserving multi-run SARIF file, so `runs[i]` is the i-th input and cross-run `sarif:` result pointers stay valid. The single positional `<output>.wip.jsonl` form is unchanged.
* NEW: Validation rule `SARIF1013.SarifReferencesMustResolve` (Error, base `Sarif` profile) reports any `artifactLocation.uri` using the `sarif:` scheme whose JSON pointer is malformed or does not resolve to an element in the log.
* NEW: Validation rule `AI1015.ProvideReciprocalGroupingRelationships` (Error, `AI` profile) reports a finding-grouping `includes`/`isIncludedBy` relationship whose reciprocal edge is missing on the target result.
* NEW: Validation rule `AI2020.ProvideConventionalGroupingDirection` (Warning, `AI` profile) reports an `includes` grouping edge that does not run from a `synthesized` run to a `generated` or `annotated` run, when both runs declare an `ai/origin`.
* NEW: Validation rule `AI1016.ProvideValidRuleId` (Error, `AI` profile) requires every `tool.driver.rules[]` id to be a CWE Weakness or a `NOVEL-<sub-id>` id, with a tailored diagnostic that names a CWE Category when one is used (e.g. `CWE-16` "Configuration").
* NEW: Public `Microsoft.CodeAnalysis.Sarif.Taxonomies.CweTaxonomy.IsKnownWeakness` and the new `CweCategories` type expose the embedded MITRE CWE Weakness-membership oracle and Category id→name map.
* NEW: `get-schema emit-finalize` serves `ai-log.schema.json`, the finalized whole-log AI contract — accepts finalize-assigned `result.ruleIndex`/`guid` and enforces the AI Error-level rules plus the per-run GHAzDO `automationDetails` shape. Completes the verb→schema map (6 of 6).
* BUG: `Run.GetFileIndex` no longer materializes a `sarif:`-scheme pointer URI (an in-log result address used by `relatedLocations` cross-links and partitioning) as a phantom entry in `run.artifacts[]`; this affects `emit-finalize` and any file-reference pass.
* BUG: `emit-run` leaves a single `versionControlProvenance` entry untouched when its `repositoryUri` names a different repository than the pipeline enlistment, instead of reconciling it against (and failing on) the pipeline `revisionId`/`branch`.
* BUG: when a CWE rule descriptor has no `name`, `emit-finalize` floors it to the id only if the CWE is a known MITRE Weakness; a Category, View, or unknown CWE is left nameless rather than normalized.

## **v5.2.0** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/v5.2.0) | [Driver](https://www.nuget.org/packages/Sarif.Driver/v5.2.0) | [Converters](https://www.nuget.org/packages/Sarif.Converters/v5.2.0) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/v5.2.0) | [Multitool Library](https://www.nuget.org/packages/Sarif.Multitool.Library/v5.2.0)
* NEW: `@microsoft/sarif` ships the native-TypeScript SARIF 2.1.0 SDK — open-typed object model, `FileRegionsCache` region/snippet resolution, `AIRuleIdConvention`, rolling-hash and optional-data enrichment, and a `serializeSarifLog` byte-identical to the .NET multitool; no CLR dependency.
* NEW: `@microsoft/sarif-multitool-ts` ships the in-process `emit-*` and `get-*` verbs and an arg-compatible `sarif` CLI, replacing the v5.1.1 publish-proof shells; no CLR dependency.

## **v5.1.1** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/v5.1.1) | [Driver](https://www.nuget.org/packages/Sarif.Driver/v5.1.1) | [Converters](https://www.nuget.org/packages/Sarif.Converters/v5.1.1) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/v5.1.1) | [Multitool Library](https://www.nuget.org/packages/Sarif.Multitool.Library/v5.1.1)
* NEW: Add the empty `@microsoft/sarif` and `@microsoft/sarif-multitool-ts` npm package shells as a publish-path proof ahead of the native-TypeScript SARIF SDK port; `scripts/BuildSarifTsForNpm.ps1` builds and stages them.
* FUN: The `ado-build.yml` pipeline builds the TypeScript npm packages on every successful build.

## **v5.1.0** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/v5.1.0) | [Driver](https://www.nuget.org/packages/Sarif.Driver/v5.1.0) | [Converters](https://www.nuget.org/packages/Sarif.Converters/v5.1.0) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/v5.1.0) | [Multitool Library](https://www.nuget.org/packages/Sarif.Multitool.Library/v5.1.0)
* BRK: Rename the four `add-*` emit verbs to the `emit-` prefix, dropping the `-reporting-` segment: `emit-results`, `emit-invocations`, `emit-rule-descriptors`, `emit-notification-descriptors`. The old names still work with a stderr deprecation and are removed in v6; `get-schema` keys follow.
* NEW: `RunEmitContext` runs the `add-*` emit pipeline in-process over a pluggable `IEmitSink` (`FileEmitSink`/`InMemoryEmitSink`): `AddResults`/`AddInvocations`/`AddRuleDescriptors`/`AddNotificationDescriptors` validate atomically and return an `EmitReport`, with no process spawn per call.
* NEW: `SarifEmitSession` composes N `RunEmitContext` shards into one multi-run log; `Finalize` resolves the runs in parallel in memory, while `FinalizeToFile` streams them one run at a time into a single atomic file (`prettyPrint` selects indented or compact).
* NEW: Add `NessusConverter` and `CisCatConverter` (`sarif convert --tool Nessus` / `--tool CisCat`), converting Tenable Nessus `.nessus` XML and CIS-CAT JSON assessment reports to SARIF.
* NEW: `project` verb projects results into flat `csv`/`tsv`/`ndjson` rows over an ordered `--columns` list; `Level` inherits `defaultConfiguration.level` then `warning`, and `Properties.<key>` (e.g. `security-severity`) falls back to `rule.properties`; one row per location.
* NEW: `sarif emit-finalize --no-repo` finalizes a scan that has no `versionControlProvenance`: it enriches as usual, elides the transient local `originalUriBaseIds` root instead of rebasing it, and stamps each run `properties.unpublishable = true`, which the publish verbs refuse.
* NEW: `publish-to-ghas` verb uploads a finalized SARIF to GitHub code scanning, deriving the target, commit, and ref from `versionControlProvenance` and reading the bearer token from the env var named by `--token-env-var` (default `GHAS_TOKEN`); refuses an unpublishable (`--no-repo`) log.
* NEW: `suppress` gains `--expression` to suppress every result matching a query expression and `--results-guids` to suppress results by `guid`; already-suppressed, non-expired results are left untouched.
* NEW: `query` adds an `IsSuppressed` expression that matches results carrying an active (non-expired) suppression, letting auditors filter by suppression status.

## **v5.0.10** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/v5.0.10) | [Driver](https://www.nuget.org/packages/Sarif.Driver/v5.0.10) | [Converters](https://www.nuget.org/packages/Sarif.Converters/v5.0.10) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/v5.0.10) | [Multitool Library](https://www.nuget.org/packages/Sarif.Multitool.Library/v5.0.10)
* BRK: Rename the `add-*` emit verbs to plural — `add-results`, `add-invocations`, `add-notification-reporting-descriptors`, `add-rule-reporting-descriptors` — reflecting that each now accepts one or many; `get-schema` verb keys follow.
* NEW: The plural `add-*` verbs accept a single JSON object or an array and validate atomically — any rejected element appends nothing — reporting the appended count and rejected element indices on stdout; an id duplicated within a batch is rejected like a cross-log duplicate.
* NEW: `sarif add-invocations` auto-stamps `endTimeUtc` only for a lone invocation object (write time ≈ completion); a batched array must carry `endTimeUtc` on every element, since one write instant cannot stand in for many invocations.
* BUG: `ZipArchiveArtifact.Stream` no longer races over the shared archive. Binary entries return an independent in-memory snapshot; textual entries throw `InvalidOperationException` directing callers to `Contents`. Behavior is now deterministic regardless of `Contents`/`Bytes` access order.

## **v5.0.9** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/v5.0.9) | [Driver](https://www.nuget.org/packages/Sarif.Driver/v5.0.9) | [Converters](https://www.nuget.org/packages/Sarif.Converters/v5.0.9) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/v5.0.9) | [Multitool Library](https://www.nuget.org/packages/Sarif.Multitool.Library/v5.0.9)
* BUG: `SARIF1010.RuleIdMustBeConsistent` now compares `ruleId` and `rule.id` case-sensitively (`StringComparison.Ordinal`); per SARIF §3.27.5 they SHALL be equal, so ids that differ only by case (e.g. `TST0003` vs `tst0003`) are now correctly flagged as inconsistent.
* BUG: `SARIF1010.RuleIdMustBeConsistent` no longer reports a present-but-whitespace `ruleId` (or `rule.id`) as absent; presence is decided by the property existing, not by a non-blank value, per SARIF §3.27.5 (content validity stays a separate concern).
* BUG: `sarif validate` and `sarif analyze` no longer crash with `ArgumentNullException` on the single-file build; `DefaultConfigurationPath` and the `--config <name>` fallback derive the assembly directory from `AppContext.BaseDirectory` when `Assembly.Location` is empty.
* BUG: `SARIF2006.UrisShouldBeReachable` no longer raises a skimmer exception when a URI such as `downloadUri` or `helpUri` uses a non-HTTP(S) scheme (e.g. `ftp:`); the rule probes only `http`/`https` URIs, the only schemes an HTTP GET can service.

## **v5.0.8** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/v5.0.8) | [Driver](https://www.nuget.org/packages/Sarif.Driver/v5.0.8) | [Converters](https://www.nuget.org/packages/Sarif.Converters/v5.0.8) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/v5.0.8) | [Multitool Library](https://www.nuget.org/packages/Sarif.Multitool.Library/v5.0.8)
* BUG: `sarif validate` and `emit-finalize --validate` no longer crash on the single-file win32 build, where `Assembly.Location` is empty; `Tool.CreateFromAssemblyData` now sources `tool.driver` identity from the assembly's version attributes instead of the on-disk version resource.
* NEW: `sarif emit-finalize` stamps GitHub Advanced Security tags on each AI security rule for GitHub-hosted runs: a CWE rule gets `["security", "external/cwe/cwe-<n>"]`, a `NOVEL-` rule gets `["security"]`. GHAS ignores `security-severity` without the `security` tag; Azure DevOps is unaffected.
* NEW: `sarif emit-finalize` collapses each result's hierarchical `ruleId` (and `result.rule.id`) to its `reportingDescriptor.id` for GitHub-hosted runs, so GitHub's classifier — which binds by `ruleId`-string equality — attaches `security-severity` and `tags`. Azure DevOps keeps the sub-id.
* NEW: `sarif emit-finalize` now stamps a neutral medium `security-severity` (`5.0`) on uncurated content — a CWE absent from `CweSecuritySeverity` or a `NOVEL-` rule — so every AI security rule carries a severity; a curated prior or producer value still wins.
* NEW: `AI1012.ProvideRuleSubId` accepts a bare `CWE-<n>` on a GitHub-hosted run (still `Error_Missing` on every other host), since that is the expected shape after the `emit-finalize` sub-id collapse.
* NEW: `Microsoft.CodeAnalysis.Sarif.Taxonomies.CweSecuritySeverity.TryGetCweNumber` parses the CWE number from a prefixed id (`CWE-89`, any case) or AI ruleId sub-id form (`CWE-89/<slug>`); a bare number (`89`), the `NOVEL-` form, and non-conforming ids yield `false`.

## **v5.0.7** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/v5.0.7) | [Driver](https://www.nuget.org/packages/Sarif.Driver/v5.0.7) | [Converters](https://www.nuget.org/packages/Sarif.Converters/v5.0.7) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/v5.0.7) | [Multitool Library](https://www.nuget.org/packages/Sarif.Multitool.Library/v5.0.7)
* BRK: `sarif merge` now coalesces inputs into one run per tool + version and no longer accepts `--merge-runs` or `--split`; use the `partition` verb to split the merged log by rule, run, or target.
* BUG: `@microsoft/sarif-multitool-win32` ships `Sarif.Multitool.exe` again, restoring `npx @microsoft/sarif-multitool` on Windows; the `win-x64` publish drops `PublishReadyToRun` (a crossgen2 failure had emptied the package) and `BuildMultitoolForNpm.ps1` now fails on any missing platform payload.
* NEW: `AI2016.ProvideEvidenceBacking` now flags a present-but-malformed `ai/evidence` value (not a JSON array) as `Warning_MalformedEvidence`.
* NEW: `AI1012.ProvideRuleSubId` now flags a malformed AI ruleId as `Error_Malformed`, distinct from a bare `CWE-<n>` (still `Error_Missing`).
* FUN: AI ruleId-convention errors now cite `docs/ai/generating-sarif.md#rule-id-convention`; the convention is documented there instead of a standalone `docs/AI-RuleId-Convention.md`.

## **v5.0.6** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/v5.0.6) | [Driver](https://www.nuget.org/packages/Sarif.Driver/v5.0.6) | [Converters](https://www.nuget.org/packages/Sarif.Converters/v5.0.6) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/v5.0.6) | [Multitool Library](https://www.nuget.org/packages/Sarif.Multitool.Library/v5.0.6)
* BRK: `sarif emit-finalize` no longer derives `security-severity` from `result.rank`; it stamps a stable hand-curated per-CWE prior (new `CweSecuritySeverity` table) for both GHAS and GHAzDO. A producer value wins; a CWE with no prior (including `NOVEL-`) stays unstamped.
* BUG: `sarif add-invocation` now accepts a `workingDirectory` anchored by `uriBaseId` alone (empty or absent `uri`), so an `emit-finalize`-rebased invocation round-trips back through the verb; a whitespace `uri` with no `uriBaseId` is still rejected.
* NEW: New public `Microsoft.CodeAnalysis.Sarif.Taxonomies.CweSecuritySeverity` exposes the curated per-CWE `security-severity` map: `TryGetSecuritySeverity`, `SecuritySeverityByCwe`, `FormatPropertyValue`, and the `PropertyName` constant.
* NEW: `AIRuleIdConvention.TryGetCweId` extracts the canonical `CWE-<n>` from any conformant AI ruleId (`CWE-89`, `CWE-89/<slug>`).
* NEW: The CWE taxonomy taxa now carry the curated `security-severity` prior as a property, and `CweTaxonomyEnricher` copies it onto CWE-matched rule descriptors (a producer-authored value is preserved) so GitHub and Azure DevOps consumers read it directly off the rule.
* NEW: `sarif get-cwe` records now carry a `securitySeverity` field (the curated per-CWE prior) in both JSON and markdown output.
* NEW: `sarif emit-run` now warns to stderr when the supplied run header carries `results` or `invocations` (use `add-result`/`add-invocation`); these are dropped at replay, and the header is still written.

## **v5.0.5** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/v5.0.5) | [Driver](https://www.nuget.org/packages/Sarif.Driver/v5.0.5) | [Converters](https://www.nuget.org/packages/Sarif.Converters/v5.0.5) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/v5.0.5) | [Multitool Library](https://www.nuget.org/packages/Sarif.Multitool.Library/v5.0.5)
* BRK: `RuleKind` is now a `[Flags]` enum (`Sarif=1, Ghas=2, GHAzDO=4, AI=8`); the GH#### rules report `RuleKind.Ghas`, and `RuleKind.Gh` is now an `[Obsolete]` alias of `Ghas`.
* BUG: `sarif emit-finalize` now adds the GHAS `security-severity` rule property only to GitHub-hosted runs (`github.com`/`*.ghe.com` provenance); Azure DevOps-hosted runs no longer receive it. A producer-authored `security-severity` is preserved on any host.
* BUG: `sarif emit-finalize` likewise adds the `primaryLocationLineHash` rolling-hash partial fingerprint only to GitHub-hosted runs; it is no longer added to Azure DevOps-hosted runs.
* NEW: `AI2011.DoNotPersistPartialFingerprints` no longer warns on a lone non-empty `primaryLocationLineHash` on a GitHub-hosted run (GitHub's raw code-scanning upload does not backfill partial fingerprints); any other key, or any partial fingerprint on a non-GitHub run, still warns.
* NEW: `SARIF2006.UrisShouldBeReachable` no longer probes a `dev.azure.com/<org>` URI whose `<org>` is a documentation placeholder (`example`, `example-org`), extending the existing RFC 2606 documentation-host carve-out.
* NEW: Every CWE taxon now carries `fullDescription` (verbatim MITRE Description + Extended Description) and a `help.text` twin of `help.markdown`; `shortDescription` is omitted when recoverable as the first sentence of `fullDescription` (SARIF §3.49.10), shrinking the taxonomy.
* NEW: `CweTaxonomyEnricher` derives `shortDescription` from the first sentence of `fullDescription` when a CWE-matched descriptor has `fullDescription` but no `shortDescription`, keeping enriched rules valid for consumers that require it (`GH2012`).
* NEW: `sarif merge --merge-runs` now aggregates `run.invocations` across merged runs and rebases each result's `provenance.invocationIndex`, so result→invocation traceability survives the merge; invocations were previously discarded.
* NEW: `FileEncoding.IsBinaryData` classifies data via a BOM check (textual) then a NUL-byte scan (binary); `FileEncoding.IsTextualData` is now its inverse, so BOM-less UTF-16/UTF-32 content is now treated as binary.
* FUN: Rename the CWE taxonomy sample `CweSample.sarif` to `CweGhasSample.sarif` (the `github.com`/GHAS variant); `CweGenerateSample.ps1 -GHAzDO` now emits a genuinely `dev.azure.com`-hosted `CweGHAzDOSample.sarif`, so the two fixtures differ by repository host.

## **v5.0.4** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/v5.0.4) | [Driver](https://www.nuget.org/packages/Sarif.Driver/v5.0.4) | [Converters](https://www.nuget.org/packages/Sarif.Converters/v5.0.4) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/v5.0.4) | [Multitool Library](https://www.nuget.org/packages/Sarif.Multitool.Library/v5.0.4)
* NEW: `sarif get-skill --list` now prints each skill's frontmatter `description` beside its name.
* NEW: `sarif emit-finalize` now stamps each minted `originalUriBaseIds` entry with a `description` whose `text` is an embedded link (§3.11.6), `[<repo>@<short-sha>](<root-at-revision URL>)`, pinning the source to its commit. A producer-supplied description is preserved.
* NEW: `sarif emit-finalize` `versionControlProvenance.mappedTo` diagnostics are now instructive: a missing `uriBaseId` names the binding to use (conventionally `SRCROOT`) and shows the fix; a base that does not resolve to a local `file://` checkout explains the transient resolution and rebase.
* NEW: `--insert RollingHashPartialFingerprints` (also in `All`) stamps each result's `primaryLocationLineHash` via the CodeQL rolling line-hash, consumed by GitHub code scanning and GHAzDO for result matching. A region-less result is hashed from line 1, per github/codeql-action.
* NEW: The emit-time AI-ruleId rejection now reports the canonical `AI1012.ProvideRuleSubId` error code (shared with the validator) and names the fallback for a bare `CWE-<n>` ruleId: kebab-case the CWE name as the sub-id (e.g., `CWE-89/sql-injection`), authored by the producer.
* NEW: `sarif emit-finalize` now derives each rule's GHAS `security-severity` from the highest `result.rank` among the results referencing it (rank 0–100 scaled to 0.0–10.0); a rule with no ranked result, and any producer-authored value, are left untouched.
* NEW: `sarif get-cwe` serves canonical MITRE CWE data from the embedded taxonomy as JSON (default) or markdown (`--format`), for named ids (`89`, `CWE-89`) or `--all`; `--concise` drops the full help markdown. Each record's `ruleIdFallback` (`CWE-<n>/<slug>`) matches `AI1012.ProvideRuleSubId`.

## **v5.0.3** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/v5.0.3) | [Driver](https://www.nuget.org/packages/Sarif.Driver/v5.0.3) | [Converters](https://www.nuget.org/packages/Sarif.Converters/v5.0.3) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/v5.0.3) | [Multitool Library](https://www.nuget.org/packages/Sarif.Multitool.Library/v5.0.3)
* BRK: `FileRegionsCache.PopulateTextRegionProperties` gains an `overwriteExistingData` parameter (default `false`) and `OptionallyEmittedData.OverwriteExistingData` now suppresses exceptions for divergence in pre-populated versus computed region properties.
* BRK: Split `AI2011.DoNotPersistFingerprints` (Note) into `AI1007.DoNotPersistFingerprints` (Error; `result.fingerprints`) and `AI2011.DoNotPersistPartialFingerprints` (Warning; `result.partialFingerprints`).
* BRK: Remove `AI1011.RedactedRunMarker`; the AI emit profile no longer validates the `ai/redacted` run marker or `ai/fullLogLocation`.
* BRK: Remove the `add-notification` verb and the `execution-notification` / `configuration-notification` event kinds; notifications now travel inline on a fully-formed `add-invocation` payload, so parallel processes each emit a self-contained invocation.
* BRK: `sarif add-invocation` now requires `executionSuccessful`, a non-whitespace `commandLine`, a `workingDirectory` with a non-whitespace `uri`, and a producer-supplied `timeUtc` on every inline notification; it auto-stamps only `endTimeUtc` when omitted.
* BRK: Rename `sarif emit-init-run` to `emit-run`.
* BRK: `emit-run` now rejects a `file:` `originalUriBaseIds["SRCROOT"]` whose path does not resolve to an existing directory on disk at receipt.
* BRK: Remove the `--srcroot` flag from `sarif emit-finalize`; the verb now derives portable artifact roots from `run.versionControlProvenance` rather than a caller-supplied root.
* BRK: `sarif emit-finalize` now requires each run to carry at least one `versionControlProvenance` entry whose `mappedTo.uriBaseId` names a declared `originalUriBaseIds` root; GitHub and Azure DevOps repository URIs are supported.
* BRK: Split `sarif add-reporting-descriptor` into `add-notification-reporting-descriptor` and `add-rule-reporting-descriptor`, removing the `--rules` flag.
* BRK: `sarif add-rule-reporting-descriptor` now gates the descriptor `id` against the full `NOVEL-` grammar (`NOVEL-` followed by a lowercase-alphanumeric kebab sub-id) rather than the `NOVEL-` prefix alone.
* BRK: Tighten the AI `result.ruleId` convention to CWE-only: `CWE-<number>/<sub-id>` or `NOVEL-<sub-id>`, where `<sub-id>` is lowercase-alphanumeric kebab (single hyphens, no leading/trailing/consecutive hyphen). CVE, OWASP, and mixed-case sub-ids are no longer accepted.
* BUG: `AddFileReferencesVisitor` no longer promotes an invocation's `workingDirectory` into `run.artifacts`; a bare location with no hashes, contents, or length adds nothing to the table.
* BUG: `FileRegionsCache.GetHashData` returns null (rather than the sha-256 of the empty string) for a path that resolves to a directory or missing file with no cached text.
* NEW: `sarif emit-finalize` rebases absolute local artifact paths to portable per-repository roots derived from `versionControlProvenance`, binding one repository to `SRCROOT` and multiple to `SRCROOT_<REPO>`; it fails closed on any local path no root resolves.
* NEW: `sarif emit-finalize` derives portable roots for `dev.azure.com` repositories — the commit-less `dev.azure.com/<org>/<project>/_git/<repo>/` root, with commit pinning carried on `versionControlProvenance.revisionId` — alongside `github.com` blob permalinks.
* NEW: `sarif emit-run` stamps `versionControlProvenance[0].mappedTo.uriBaseId = "SRCROOT"` when it auto-fills a single source-repo entry and the run declares an `originalUriBaseIds["SRCROOT"]` root.
* NEW: `sarif emit-finalize` derives portable roots for GitHub `<slug>.ghe.com` (data-residency / Enterprise Managed Users) hosts alongside `github.com`; the GitHub host set is an allow-list and custom-hostname GitHub Enterprise Server deployments are rejected.
* NEW: `sarif emit-finalize` normalizes GitHub SSH and scp-style `repositoryUri` clone URLs (`git@github.com:owner/repo.git`, `ssh://git@github.com/owner/repo`) to https before deriving a root; Azure DevOps SSH URLs are rejected with a pointer to the https clone URL.
* NEW: `sarif emit-finalize` rejects any `versionControlProvenance[].repositoryUri` carrying embedded credentials (`account@` or `account:password@`), and rejects the legacy `<org>.visualstudio.com` Azure DevOps host in favor of `dev.azure.com`.
* NEW: `sarif emit-run` strips userinfo from a `BUILD_REPOSITORY_URI` read from the Azure DevOps pipeline environment before stamping `versionControlProvenance[].repositoryUri`, so a PAT-bearing or `<org>@dev.azure.com` clone URL yields a clean identity.
* NEW: `sarif emit-run` validates at receipt that every `versionControlProvenance[].repositoryUri` has a shape from which `emit-finalize` can derive a portable root, failing on an unsupported host or malformed path.
* NEW: Add AI emit-profile input schemas — `ai-run`, `ai-result`, `ai-invocation`, `ai-notification-reporting-descriptor`, and `ai-rule-reporting-descriptor`.
* NEW: `sarif get-schema <verb>` writes the AI input schema for an emit verb to stdout or `--output`; `--list` enumerates the available verbs.
* NEW: `sarif get-skill <skill>` writes an embedded agent skill to stdout or `--output`, rewriting its repo-relative links to commit-pinned `raw.githubusercontent.com` permalinks; `--list` enumerates the available skills.
* NEW: `sarif publish-to-ghazdo <sarif>` uploads a finalized SARIF to GitHub Advanced Security for Azure DevOps, deriving the `dev.azure.com` target from `versionControlProvenance`; the bearer secret is read from the `--token-env-var` env var (Entra token sent as Bearer, PAT as Basic).

## **v5.0.2** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/v5.0.2) | [Driver](https://www.nuget.org/packages/Sarif.Driver/v5.0.2) | [Converters](https://www.nuget.org/packages/Sarif.Converters/v5.0.2) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/v5.0.2) | [Multitool Library](https://www.nuget.org/packages/Sarif.Multitool.Library/v5.0.2)
* BRK: Replace `scripts/Generate-CweTaxonomy.ps1` with `scripts/generate_cwe_taxonomy.py` (Python 3, stdlib only) so the CWE taxonomy regenerates on Linux, macOS, and Windows without `pwsh`.
* NEW: `multitool emit-init-run` populates `run.versionControlProvenance` (`repositoryUri`, `revisionId`, `branch`) from Azure DevOps (`TF_BUILD`) and GitHub Actions (`GITHUB_ACTIONS`) CI environment variables; cross-source disagreement fails the verb.
* BUG: Drop `AI1015.ProvideRunDefaultSourceLanguage`; AI runs are no longer required to set `run.defaultSourceLanguage`.
* BUG: `SARIF1012.MessageArgumentsMustBeConsistentWithRule` no longer throws `NullReferenceException` when `result.message.id` is set but `result.ruleId` does not resolve (no matching rule by id, ruleIndex, or hierarchical base).
* BUG: `SARIF1001.RuleIdentifiersMustBeValid` now exempts AI-origin runs (`properties["ai/origin"]` set) from the case-fold-equality check on notification descriptors, matching `SARIF2009.ConsiderConventionalIdentifierValues`. Strict-identical `id`/`name` pairs still fire universally.

## **v5.0.1** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/v5.0.1) | [Driver](https://www.nuget.org/packages/Sarif.Driver/v5.0.1) | [Converters](https://www.nuget.org/packages/Sarif.Converters/v5.0.1) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/v5.0.1) | [Multitool Library](https://www.nuget.org/packages/Sarif.Multitool.Library/v5.0.1)
* BRK: `multitool emit-init-run` removes the twelve typed content flags shipped in v5.0.0 (`--tool-driver-name`, `--tool-version`, `--tool-driver-semantic-version`, `--information-uri`, `--organization`, `--automation-guid`, `--automation-correlation-guid`, `--ai-origin`, `--vcp-repositoryuri`, `--vcp-revisionid`, `--vcp-branch`, `--srcroot`) and consumes a SARIF `Run` JSON document via `--input <path>` or stdin instead, matching the contract of `add-result` / `add-notification` / `add-reporting-descriptor`. `--force-overwrite` is retained.
* BRK: `Microsoft.CodeAnalysis.Sarif.Multitool.AdoPipelineContext.ApplyTo(Run)` is replaced by `bool TryApplyTo(Run run, out string error)`; stamps `automationDetails.id` and the four `azuredevops/pipeline/build/*` properties only when absent and returns false on per-field conflict.
* NEW: `multitool emit-init-run` accepts the SARIF `Run` partial-document shape `SarifEventReplayer` already supports (`tool`, `language`, `columnKind`, `defaultEncoding`, `defaultSourceLanguage`, `originalUriBaseIds`, `versionControlProvenance`, `automationDetails`, `baselineGuid`, `redactionTokens`, …), unblocking multiple `versionControlProvenance` entries and arbitrary attached `properties` bags the flag surface could not encode.
* NEW: Add `multitool add-invocation` verb that appends a SARIF `invocation` JSON object (`--input <path>` or stdin) to the staged event log as a `SarifEventKinds.Invocation` event. `SarifEventReplayer` strips header-carried `invocations`, so this is the only path producers have to populate `run.invocations[]`.
* NEW: Reintroduce `RuleKind.Ado` as an `[Obsolete]` alias for `RuleKind.GHAzDO`.

## **v5.0.0** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/v5.0.0) | [Driver](https://www.nuget.org/packages/Sarif.Driver/v5.0.0) | [Converters](https://www.nuget.org/packages/Sarif.Converters/v5.0.0) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/v5.0.0) | [Multitool Library](https://www.nuget.org/packages/Sarif.Multitool.Library/v5.0.0)
* BRK: Hashing API consolidated around a new `HashAlgorithms` `[Flags]` enum (`Sha1`, `Sha256`, `Sha512`, `GitBlobSha1`, plus `Default = Sha256`). SHA-1 is no longer included in default hash emission; callers that need SHA-1 must opt in by passing `HashAlgorithms.Sha1` (alone or combined). Affected public surface:
  - `SarifLogger` constructors accept a new `HashAlgorithms hashAlgorithms = HashAlgorithms.Default` parameter (added at the end of both ctors); the legacy ctor signatures are removed. When a caller supplies a custom `FileRegionsCache`, the cache's `HashAlgorithms` wins and the logger's parameter is ignored.
  - `FileRegionsCache` constructor accepts a new `HashAlgorithms hashAlgorithms = HashAlgorithms.Default` parameter and exposes a public `HashAlgorithms` property. The cache now reads raw on-disk bytes (via `IFileSystem.FileOpenRead`) when computing hashes, which fixes a latent issue where hashes were previously computed over a UTF-8 re-encoding of decoded text for files whose on-disk encoding included a BOM or differed from UTF-8.
  - `Artifact.Create` accepts a new `HashAlgorithms hashAlgorithms = HashAlgorithms.Default` parameter (added at the end). The method now suppresses emission of an empty `"hashes": {}` object when no algorithm produces a value (e.g., `HashAlgorithms.None`, or an all-null `HashData`).
  - `Run.GetFileIndex` accepts new `IFileSystem fileSystem = null` and `HashAlgorithms hashAlgorithms = HashAlgorithms.Default` parameters (both added at the end), threaded to `Artifact.Create`. When a caller flows a non-default `IFileSystem` through `Artifact.Create` (e.g., a mock for testing, or a sandboxed adapter), it now reaches the hash-computation path consistently.
  - `HashUtilities` collapses its overload set: the parameterless-algorithm shims `ComputeHashes(string, IFileSystem)`, `ComputeHashes(Stream)`, and `ComputeHashesForText(string)` are removed; the remaining overloads accept an optional `HashAlgorithms algorithms = HashAlgorithms.Default`. `MultithreadedComputeTargetFileHashes` also gains optional `IFileSystem fileSystem = null` and `HashAlgorithms algorithms = HashAlgorithms.Default` parameters.
  - `HashData` is modernized: positional constructors are removed in favor of object-initializer syntax (`new HashData { Sha256 = "...", GitBlobSha1 = "..." }`); the existing properties are now settable. A new `Sha512` property is added; `ToDictionary()` emits the `sha-512` key when set. `git-blob-sha-1` is lowercase hex; SHA-1, SHA-256, and SHA-512 are uppercase hex (consistent with prior SHA-1 / SHA-256 behavior).
* BRK: Rename the embedded CWE-taxonomy assets `CWE.sarif` / `CWE.brief.md` to `CweTaxonomy.sarif` / `CweTaxonomy.brief.md`; the manifest LogicalName and `CweTaxonomy.SarifResourceName`/`BriefResourceName` constants change accordingly. The taxonomy now emits each `taxon.name` as a strict Pascal-case identifier conformant with `SARIF2012.ProvideRuleProperties` (e.g. `CrossSiteScripting`, `SqlInjection`, `UseOfHardCodedCredentials`), and preserves the catalog's original long title in a new `taxon.properties["cwe/title"]` bag so the human-readable name isn't lost.
* BRK: Rename the `Ado` ruleset to `GHAzDO` (precise casing: `GH` + `Az` + `DO`, reflecting "GitHub Advanced Security for Azure DevOps"). The `RuleKind.Ado` enum value becomes `RuleKind.GHAzDO`; rule IDs `ADO1011.ReferenceFinalSchema`–`ADO1018.ProvideRequiredToolProperties` and `ADO2012.ProvideRequiredReportingDescriptorProperties` become `GHAzDO1011.ReferenceFinalSchema`–`GHAzDO1018.ProvideRequiredToolProperties` and `GHAzDO2012.ProvideRequiredReportingDescriptorProperties`; rule class names follow (`AdoProvideRequiredResultProperties` → `GHAzDOProvideRequiredResultProperties`, etc.); resource keys, `RuleId.*` constants, and prose ("ADO Advanced Security service" → "GHAzDO (GitHub Advanced Security for Azure DevOps) service") update accordingly. Existing suppression files and policy configurations referencing the old IDs must be updated.
* BRK: Strip editorial prefixes from the AI notification taxonomy. Descriptor ids now name the concern only — `DECISION`, `RULED-OUT`, `DATA-ACCESS-DENIED`, `LEARNING-SIGNAL`, `TOOL-UNAVAILABLE`, etc. The previous `AI/EXEC/*` and `AI/CFG/*` prefixes are removed; the same id MAY now legally appear in both notification arrays. `add-notification` defaults to `toolExecutionNotifications`; new `--config` (`-c`) switch routes to `toolConfigurationNotifications`. `SarifEventKinds.Notification` splits into `ExecutionNotification` and `ConfigurationNotification`; the replayer routes each to the matching invocation array.
* BRK: Remove `AI1014.ExecutionNotificationPlacement` — its sole purpose was the now-dropped prefix-vs-array consistency check. Rename `AI2018.ProvideExecutionSignalArtifact` to `ProvideLearningSignalArtifact`; the id literal it checks changes from `AI/EXEC/ALAS-SIGNAL` to `LEARNING-SIGNAL`.
* NEW: `HashAlgorithms.GitBlobSha1` opt-in computes a SHA-1 over `"blob " + length + "\0" + content` (the same construction `git hash-object <file>` uses), emitted under the artifact-hashes dictionary key `git-blob-sha-1`. The value is computed over the raw on-disk bytes and is therefore sensitive to line-ending configuration; matching a server-persisted git blob SHA requires the on-disk bytes to match what git stored. Producible for any seekable stream or file path; a non-seekable stream is buffered into memory as a fallback. The stream-based overload hashes from the stream's current position to its end, so the value matches `git hash-object` exactly when the stream is positioned at zero.
* NEW: `HashAlgorithms.Sha512` opt-in computes SHA-512 in a single pass alongside the other selected algorithms; emitted under the artifact-hashes dictionary key `sha-512` (uppercase hex).
* NEW: Add `Microsoft.CodeAnalysis.Sarif.Taxonomies.CweTaxonomy` — loads the embedded MITRE cwec_v4.20 catalog (969 entries) as SARIF (`Load`) or compact markdown table (`LoadBrief`); filtered by `CweStatus` flag, default `Stable | Draft | Incomplete`.
* NEW: Add `Microsoft.CodeAnalysis.Sarif.Taxonomies.CweTaxonomyEnricher.Enrich(Run, CweStatus)` — fills empty `name`/`shortDescription`/`fullDescription`/`helpUri`/`help` on `reportingDescriptor` instances whose `id` matches `CWE-NNNN`; producer-supplied fields are preserved.
* NEW: Add incremental SARIF authoring foundation in the new `Microsoft.CodeAnalysis.Sarif.Emit` namespace. Producers can author a SARIF log across multiple process invocations via an append-only JSONL event log:
  * `SarifEventLogWriter` / `SarifEventLogReader` — versioned event log (kinds: `run-header`, `result`, `invocation`, `notification`); forward-compatible reader.
  * `SarifEventReplayer` — replays an event log into a `SarifLog`, auto-registering `tool.driver.rules` and routing notifications to the last invocation.
  * `AtomicSarifWriter` — writes via a same-directory temp file + `File.Move(overwrite: true)` so readers never see a partial file.
* NEW: Add `multitool emit-init-run` and `multitool emit-finalize` verbs that bookend the incremental authoring flow. `emit-init-run` opens `<output>.sarif.wip.jsonl` with tool metadata and VCP; `emit-finalize` replays it, applies CWE enrichment (`--no-cwe-enrichment` to skip), atomically writes the final SARIF, and removes the wip (`--keep-wip` to retain).
* NEW: Add `multitool add-result` and `multitool add-notification` verbs that append a fully-formed SARIF result (or notification) JSON object — supplied via `--input <path>` or stdin — to the staged event log. `add-result` validates `result.ruleId` against `AIRuleIdConvention` at receipt; rejection prints the `AI1012.ProvideRuleSubId` code to stderr without appending. Payloads are parsed with `DateParseHandling.None` and stdin decoded as UTF-8.
* NEW: Add `Microsoft.CodeAnalysis.Sarif.Emit.AIRuleIdConvention` and `AIRuleIdConventionException` (error code `AI1012`). Every AI-emitted `result.ruleId` must take taxonomy sub-id form (`BASE/sub-id`, e.g. `CWE-89/kql-injection`) or NOVEL escape hatch (`NOVEL-<sub-id>`); the NOVEL- form does not accept a slash. `AI1012.ProvideRuleSubId` recognizes the NOVEL- prefix and stays silent on conformant ids.
* NEW: Internal — `Sarif.Multitool.Program.Main` now uses the non-generic `Parser.ParseArguments(args, params Type[])` overload to lift the 16-verb ceiling.
* NEW: Extend `SARIF2004.OptimizeFileSize` to flag explicit emission of the `-1` "unset index" sentinel (§3.4) on `index`, `ruleIndex`, and `parentIndex` — semantically equivalent to omitting the property but inflates the log. Resolves #2910.
* NEW: Add `multitool emit-finalize --srcroot <uri>` that rewrites `run.originalUriBaseIds["SRCROOT"].uri` after `InsertOptionalDataVisitor` enrichment but before serialization. Producers emit with a local `file://` SRCROOT so the visitor can read sources for snippets, contextRegion, and sha-256, then ship the SARIF with a portable canonical anchor (e.g. `https://github.com/<org>/<repo>/blob/<branch>/`).
* NEW: Add `multitool emit-finalize --embed-text-files` to fold `OptionallyEmittedData.TextFiles` into the always-on enrichment so the finalized SARIF carries embedded `artifacts[].contents.text` for textual sources. Off by default; produces self-contained logs when on.
* NEW: Add `multitool emit-finalize --validate` that runs the SARIF + AI validation rule kinds against the finalized SARIF and fails (exit FAILURE) when any error-level findings are reported. Warnings and notes are summarized but non-blocking. Pairs with `emit-finalize` to make full-log validation an opt-in gate at the producer's authoring boundary.
* NEW: Add four `emit-init-run` flags that populate run-header AI-profile metadata: `--tool-driver-semantic-version` (sets `tool.driver.semanticVersion`), `--automation-guid` and `--automation-correlation-guid` (canonical 8-4-4-4-12 GUID; populates `run.automationDetails.guid` / `correlationGuid`), and `--ai-origin` (one of `generated`/`annotated`/`synthesized`; sets `run.properties["ai/origin"]`). When `--srcroot` and `--vcp-repositoryuri` are both supplied, the versionControlProvenance entry's `mappedTo.uriBaseId` is set to `SRCROOT` (satisfies `AI1004.ProvideVersionControlProvenance`).
* NEW: Add `CweGenerateSample.ps1` + the deterministic `CweSample.sarif` fixture it produces. The script (now zero-parameter) writes the fully-enriched fixture next to itself; `CweGeneratedSampleTests` hashes before/after as the regression gate. The fixture passes `validate --rule-kind Sarif;AI --level Error;Warning;Note` with zero errors and zero warnings. Convention: every taxonomy's `<Tax>GenerateSample.ps1` produces a `<Tax>Sample.sarif` fixture.
* NEW: SARIF validation rules `SARIF2002.ProvideMessageArguments`, `SARIF2009.ConsiderConventionalIdentifierValues`, `SARIF2014.ProvideDynamicMessageContent`, and `SARIF2015.EnquoteDynamicMessageContent` now self-suppress when the containing run declares an `ai/origin` marker (any non-empty `run.properties["ai/origin"]` value triggers suppression). These four style-class rules give human-author guidance that does not apply to AI-emitted content: AI scanners render `message.text` per-result rather than via `message.id`+`arguments` (SARIF2002), use `NOVEL-` ids as the documented escape hatch from conventional ruleId forms (SARIF2009), and ship rule descriptors with direct messages rather than `{N}` placeholders (SARIF2014/2015). Correctness-class rules (`SARIF2003.ProvideVersionControlProvenance`, 2006, 2010, 2011, 2012, 2013, 2016) and the ADO ingestion rules continue to apply uniformly. Adds `SarifValidationSkimmerBase.IsAIOriginRun(Run)` as the shared detection helper.
* NEW: `--rule-kind` argument now binds case-insensitively. `--rule-kind ghazdo`, `--rule-kind GHAzDO`, and `--rule-kind GHAZDO` all parse to `RuleKind.GHAzDO`; the same applies to `sarif`/`gh`/`ghas`/`ai`.
* NEW: `GHAzDO1019.ProvidePipelineProperties` — when `run.automationDetails` is present, validates the four `azuredevops/pipeline/build/*` keys on `automationDetails.properties` that Azure DevOps Advanced Security ingestion requires: `buildDefinitionId` (integer, non-zero), `buildDefinitionName` (non-empty string), `phaseId` (GUID, not the empty GUID), and `phaseName` (non-empty string). Error level.
* NEW: `GHAzDO1020.ProvideAutomationDetailsIdFormat` — when `run.automationDetails.id` is present, validates that it starts with the canonical `azuredevops/pipeline/build/` prefix so downstream parsing of `<org>/<project>/<buildDefId>/<phaseId>/<branch>/<buildId>` succeeds. Error level.
* NEW: `emit-init-run` auto-stamps `automationDetails.id` (canonical `azuredevops/pipeline/build/...` form) and the four `azuredevops/pipeline/build/*` properties validated by `GHAzDO1019.ProvidePipelineProperties`/1020 from the standard ADO pipeline environment variables when `TF_BUILD=True`. Reads `SYSTEM_COLLECTIONURI`, `SYSTEM_TEAMPROJECTID`, `BUILD_DEFINITIONID` (with `SYSTEM_DEFINITIONID` fallback), `BUILD_DEFINITIONNAME`, `BUILD_BUILDID`, `SYSTEM_PHASEID` (with `SYSTEM_JOBID` fallback), `SYSTEM_PHASENAME` (with `SYSTEM_JOBNAME` fallback), and `BUILD_SOURCEBRANCH`. Partial or malformed env state fails the verb with a per-variable diagnostic before any file is written. Composes with `--automation-guid` / `--automation-correlation-guid`. Adds `Microsoft.CodeAnalysis.Sarif.Multitool.AdoPipelineContext`.
* NEW: `CweGenerateSample.ps1 -GHAzDO` produces `CweGHAzDOSample.sarif` — an "AI scanner in an ADO pipeline" companion to `CweSample.sarif`. Validates under `--rule-kind Sarif;AI;GHAzDO` with zero findings; `CweGeneratedSampleTests` gates both fixtures byte-identically.
* NEW: `CweGenerateSample.ps1` derives `--vcp-repositoryuri` and the `emit-finalize --srcroot` prefix from `git -C $repoRoot remote get-url origin`, falling back to `https://github.com/microsoft/sarif-sdk` when origin is unset; on the canonical clone the generated fixtures are byte-identical to the previous hardcoded form. GitHub origins get a `<repo>/blob/main/` SRCROOT; other hosts (including Azure DevOps) get the bare repo URL with a trailing slash.
* NEW: Add `src/Sarif/Taxonomies/PublishSampleToGhazdo.ps1` — POSTs a gzipped SARIF to the GHAzDO SARIFs ingestion endpoint (`/{org}/{project}/_apis/alert/repositories/{repo}/sarifs?api-version=7.2-preview.1` on `advsec.dev.azure.com`, fallback `dev.azure.com`) with `Content-Type: application/octet-stream` and no `Content-Encoding` header. Target organization/project/repository are parsed from `runs[0].versionControlProvenance[0].repositoryUri` (supports `https://dev.azure.com/{org}/{project}/_git/{repo}` and `https://{org}.visualstudio.com/{project}/_git/{repo}`); the PAT is read from the `ADO_PAT` environment variable.
* NEW: Add `multitool add-reporting-descriptor` verb that appends a SARIF `reportingDescriptor` (from `--input <path>` or stdin) to the staged event log. Default target is `run.tool.driver.notifications[]`; `--rules` retargets to `run.tool.driver.rules[]` and gates the descriptor `id` against `AIRuleIdConvention.IsNovel` (taxonomy-mapped descriptors such as `CWE-89` come from the taxonomy enricher, not this verb). Duplicate `id` within a single event log — against either a prior descriptor event or a descriptor pre-populated on the run-header — is rejected on receipt. Adds `SarifEventKinds.RuleDescriptor` (`rule-descriptor`) and `SarifEventKinds.NotificationDescriptor` (`notification-descriptor`); the replayer merges producer-supplied descriptors into the target list before result-driven auto-registration, so an explicit NOVEL- descriptor pre-empts the minimal one that would otherwise be synthesized from a result's `ruleId`.
* BUG: `SarifUtilities.SarifSchemaUri` now points at the OASIS-final `https://schemastore.azurewebsites.net/schemas/json/sarif-2.1.0.json` instead of the `…sarif-2.1.0-rtm.6.json` prerelease alias. Adds `SarifUtilities.FinalV210SchemaUri`. The rtm.6 URL and `schemastore.org` aliases remain accepted by `SARIF1011.ReferenceFinalSchema`/`ADO1011.ReferenceFinalSchema`/`GH1011` and `PrereleaseCompatibilityTransformer`.
* BUG: `EnumConverter`, `FlagsEnumConverter`, `SarifVersionConverter`, and `DateTimeConverter` produced corrupted output when routed through `JToken.FromObject` or any other `JTokenWriter` target. Text-path output is byte-identical.
* BUG: Fix `AccessViolationException` in `EnumeratedArtifact.RetrieveDataFromStream` when the caller-provided stream's `Seek` re-enters native code (e.g. ASP.NET WebAPI's `SeekableBufferedRequestStream` over IIS's `HttpBufferlessInputStream`). Always rewind via `PeekableStream` instead of trusting `Stream.CanSeek`.
* BUG: `SARIF2017.ProvideRequiredRegionProperties` no longer fires on physical locations whose region uses `charOffset`/`charLength` or `byteOffset`/`byteLength` form per §3.30 instead of `startLine`. Message text now enumerates the three valid whole-artifact-region shapes. Resolves #2909.
* BUG: `AI1010.ProvideEvidenceBackingUri` and `AI2016.ProvideEvidenceBacking` now accept JSON-array `backing`/`strength` values in `ai/evidence` (in addition to single strings) instead of throwing `InvalidCastException` (surfaced as `ERR998`). AI1010 fires one finding per non-resolving `sarif:` URI in the array. Resolves #2908.
* BUG: `CweGenerateSample.ps1 -GHAzDO` no longer crashes when re-run inside a real ADO pipeline. The deterministic-fixture env override now sets the `SYSTEM_DEFINITIONID` / `SYSTEM_JOBID` / `SYSTEM_JOBNAME` fallback vars alongside their primaries so `AdoPipelineContext.TryDetect`'s "disagrees with" cross-check (BUILD_DEFINITIONID vs SYSTEM_DEFINITIONID) doesn't fire against the agent's injected values.

## **v4.6.4** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/v4.6.4) | [Driver](https://www.nuget.org/packages/Sarif.Driver/v4.6.4) | [Converters](https://www.nuget.org/packages/Sarif.Converters/v4.6.4)  | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/v4.6.4) | [Multitool Library](https://www.nuget.org/packages/Sarif.Multitool.Library/v4.6.4)
* BUG: Drop the missing-`partialFingerprints` check from `BaseProvideRequiredResultProperties` (`Base1015.ProvideRequiredResultProperties`), which removes the firing for `ADO1015.ProvideRequiredResultProperties`/`ADO1017.ProvideRequiredPhysicalLocationProperties` and GH1015/GH1017. Both Advanced Security for Azure DevOps and GitHub code scanning compute `partialFingerprints` automatically when omitted, so the `error`-level "this property is required by the {service} service" message was misleading. See [GHAZDO third-party SARIF docs](https://learn.microsoft.com/azure/devops/repos/security/github-advanced-security-code-scanning-third-party) (Sprint 245 `ruleId` inclusion, Sprint 255 `advancedsecurity.publish.allowmissingpartialfingerprints`) and [GitHub code scanning SARIF support — Fingerprint generation](https://docs.github.com/code-security/code-scanning/integrating-with-code-scanning/sarif-support-for-code-scanning#fingerprint-generation). AI producers are already advised against persisting fingerprints by `AI2011.DoNotPersistFingerprints`.
* BRK: Rename `Microsoft.CodeAnalysis.Sarif.Multitool.OptionsInterpretter` (and its test class `OptionsInterpretterTests`) to `OptionsInterpreter` / `OptionsInterpreterTests` (single `t`). External callers of `Sarif.Multitool.Library` constructing `new OptionsInterpretter(...)` must update to `new OptionsInterpreter(...)`.
* NEW: Add `partition` multitool verb that splits one SARIF log into many by strategy (`PerRule` (default), `PerRunPerRule`, `PerRun`, `PerResult`, `PerRunPerTarget`, `PerRunPerTargetPerRule`, `PerIndexList`). Wraps `SarifPartitioner.Partition`, so each output gets its `tool.driver.rules` and `run.artifacts` pruned to only what the partition references.
* NEW: Add `SplittingStrategy.PerIndexList` plus the `--indices` mini-language for explicit per-result bucket assignment: `<runId>:<r1>,<r2>;<runId>:...|<bucket>...`, with bare-int shorthand for run 0 and SARIF URL fallback (`sarif:/runs/X/results/Y`, §3.10.3). Optional `--spillover-bucket NAME` captures uncovered results; `--strict-coverage` errors on uncovered results. Duplicate or out-of-range addresses error.
* NEW: Add public SDK helper `Microsoft.CodeAnalysis.Sarif.Writers.PartitionFunctions` (`ForStrategy`, `ForIndexList`, `ParseIndexSpec`, `ResultAddress`) to centralize partition-key derivation across SDK consumers.
* BUG: Fix `System.ArgumentException: Illegal characters in path.` thrown from `MultithreadedAnalyzeCommandBase.IsOpcArtifact` on .NET Framework when an artifact's URI yields a file path containing characters illegal in a Windows path (e.g., the `?` of a URI query string, or `|`, `<`, `>`, `"`). The path is now sanitized via `PathExtensions.ReplaceInvalidCharInFileName` before being passed to `Path.GetExtension`.
* BUG: Fix `InvalidOperationException: Collection was modified` thrown from `Newtonsoft.Json.JsonSerializerInternalWriter.SerializeDictionary` inside `SarifLogger.Dispose` on .NET Framework when `SarifRewritingVisitor.VisitReportingDescriptor` ran concurrently with serialization on a peer logger that shared the same `ReportingDescriptor` instance. The visitor now builds a new `MessageStrings` dictionary and assigns the field atomically, so any concurrent reader sees a stable dictionary that nobody is mutating.

## **v4.6.3** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/v4.6.3) | [Driver](https://www.nuget.org/packages/Sarif.Driver/v4.6.3) | [Converters](https://www.nuget.org/packages/Sarif.Converters/v4.6.3)  | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/v4.6.3) | [Multitool Library](https://www.nuget.org/packages/Sarif.Multitool.Library/v4.6.3)
* BRK: Renumber AI validation rules for RFC 2119 compliance (`AI1xxx` = MUST/SHALL error; `AI2xxx` = SHOULD warning/note). `AI2006.ProvideMessageMarkdown` → `AI1005.ProvideMessageMarkdown`, `AI1007.ProvideExploitability` → `AI2014.ProvideExploitability`. The `AI3xxx` series is eliminated.
* NEW: Add `AI1010.EvidenceBackingResolvable` (error) — every `sarif:` URI in `ai/evidence[].backing` SHALL resolve to an element within the log file (§3.10.3).
* NEW: Add `AI1011.RedactedRunMarker` (error) — `ai/redacted` SHALL be `true` or absent (never `false`); when `true`, `run.redactionTokens` SHALL be non-empty; `ai/fullLogLocation` SHALL NOT appear unless `ai/redacted` is `true`.
* NEW: Add `AI1012.ProvideRuleSubId` (error) — AI-generated results MUST carry a hierarchical sub-component on `result.ruleId` beyond the base `reportingDescriptor.id`.
* NEW: Add `AI1013.NotificationAssociatedRuleResolvable` (error) — if `notification.associatedRule` is present, it SHALL resolve to a valid rule in `tool.driver.rules[]` or an extension's `rules[]`.
* NEW: Add `AI1014.ExecutionNotificationPlacement` (error) — `AI/EXEC/*` descriptors SHALL appear only in `toolExecutionNotifications`; `AI/CFG/*` descriptors SHALL appear only in `toolConfigurationNotifications`.
* NEW: Add `AI2015.ProvideAttackerPosition` (warning) — each result SHOULD declare `ai/attackerPosition`. Follows the all-or-nothing pattern.
* NEW: Add `AI2016.EvidenceBackingConsistency` (warning) — an `ai/evidence[]` entry with `strength: "demonstrated"` SHOULD carry non-empty `backing`.
* NEW: Add `AI2017.ProvideNotificationDescriptor` (warning) — every notification SHOULD have a `descriptor` that resolves to a `reportingDescriptor` in `tool.driver.notifications[]`.
* NEW: Add `AI2018.ProvideExecutionSignalArtifact` (note) — `AI/EXEC/ALAS-SIGNAL` notifications SHOULD include a `locations[]` entry referencing a valid artifact with `roles` containing `"attachment"`.
* NEW: Add `AI2019.ProvideNotificationTimestamp` (note) — notifications SHOULD include `timeUtc` for execution timeline reconstruction.

## **v4.6.2** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/v4.6.2) | [Driver](https://www.nuget.org/packages/Sarif.Driver/v4.6.2) | [Converters](https://www.nuget.org/packages/Sarif.Converters/v4.6.2)  | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/v4.6.2) | [Multitool Library](https://www.nuget.org/packages/Sarif.Multitool.Library/v4.6.2)
* NEW: Add `AI1003.ProvideRequiredRegionProperties` validation rule — error when result locations lack a `region` or required region properties. Mirrors `SARIF2017.ProvideRequiredRegionProperties` at error level for AI profile.
* NEW: Add `AI1004.ProvideVersionControlProvenance` validation rule — error when `run.versionControlProvenance` is missing or empty. Ensures AI findings are traceable to source control.
* NEW: Add `AI2006.ProvideMessageMarkdown` validation rule — error when AI-generated findings do not include `message.markdown`.
* NEW: Add `AI1007.ProvideExploitability` validation rule — warns when `result.properties["ai/exploitability"]` is missing or contains an unrecognized value (valid: `demonstrated`, `poc`, `theoretical`). Follows the suppressions pattern (§3.27.23): exploitability must be present on all results or absent from all results; mixed presence is flagged as a data quality error.
* NEW: Add `AI1012.ProvideAIHandoff` validation rule — notes when `run.properties["ai/handoff"]` is missing or empty. This property is intended to provide human-readable handoff instructions for triaging and acting on AI-generated findings.
* NEW: Add `SARIF2017.ProvideRequiredRegionProperties` validation rule — warns when result locations lack a `region` or `startLine`. Fires in standard profile only (`--rule-kind Sarif`).
* NEW: Add `RuleKind.AI` to `SARIF2010.ProvideCodeSnippets` and `SARIF2011.ProvideContextRegion` so these rules fire under `--rule-kind AI` with no configuration file needed.
* DEL: Remove `policies/ai.config.xml` — AI validation now works zero-config via `--rule-kind AI`.

## **v4.6.1** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/v4.6.1) | [Driver](https://www.nuget.org/packages/Sarif.Driver/v4.6.1) | [Converters](https://www.nuget.org/packages/Sarif.Converters/v4.6.1)  | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/v4.6.1) | [Multitool Library](https://www.nuget.org/packages/Sarif.Multitool.Library/v4.6.1)
* NEW: Add health check query parameter support for `--post-uri` validation. The driver now appends `?healthcheck=true` to POST URIs during validation and accepts HTTP 202 (Accepted), or 422 (Unprocessable Entity) as valid responses. This provides better support for endpoints that implement health check functionality while maintaining backwards compatibility with servers that return 422 for empty payloads.
* NEW: `SarifLogger.AnalyzingTarget` now optionally emits an explicit artifacts table entry (with `AnalysisTarget` role) for every scan target when `OptionallyEmittedData.AnalysisTargets` is set via `--insert`.

## **v4.6.0** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/v4.6.0) | [Driver](https://www.nuget.org/packages/Sarif.Driver/v4.6.0) | [Converters](https://www.nuget.org/packages/Sarif.Converters/v4.6.0)  | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/v4.6.0) | [Multitool Library](https://www.nuget.org/packages/Sarif.Multitool.Library/v4.6.0)
* BRK: Remove defunct and unsupported `kusto` command in `Sarif.Multitool`.
* BRK: Remove support for .NET Core 3.1 and .NET 6.0 in preference of a [supported version of .NET](https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core), `net8.0`.
* BRK: Remove `HashData.MD5`, `HashUtilities.ComputeMD5Hash` due to the inherent insecurity of this algorithm.
* BRK: 'HashUtilities.ComputeHash' no longer generates MD5 hashes (only SHA1 and SHA256).
* DEP: Remove dependency on `Microsoft.Azure.Kusto.Data`.
* DEP: Update `Azure.Identity` reference from 1.10.2 to 1.13.1 in `WorkItems` and `Sarif.Multitool.Library` to resolve [CVE-2024-29992](https://github.com/advisories/GHSA-wvxc-855f-jvrv) and other CVEs.
* DEP: Update `Azure.Core` from 1.35.0 to 1.41.1 to satisfy minimum requirement of `Azure.Identity` 1.12.1 (that has no known vulnerabilities).
* DEP: Update `System.Text.Encodings.Web` from 5.0.1 to 6.0.0 (required by transitive closure of dependency requirements from other updates).
* DEP: Update all `Newtonsoft.Json` references to 13.0.3 to resolve [CVE-2024-21907](https://nvd.nist.gov/vuln/detail/CVE-2024-21907).
* DEP: Update `Microsoft.Data.SqlClient` from 2.1.7 to 5.2.2 so its dependencies `Microsoft.IdentityModel.JsonWebTokens` and `System.IdentityModel.Tokens.Jwt` upgrade to non-vulnerable version 6.35.0 (https://github.com/dotnet/aspnetcore/security/advisories/GHSA-59j7-ghrg-fj52).
* BUG: Resolve process hangs when a file path is provided with a wildcard, but without a `-r` (recurse) flag during the multi-threaded analysis file enumeration phase.
* BUG: Fix error `ERR997.NoValidAnalysisTargets` when scanning symbolic link files.
* BUG: Fix error `ERR997.NoValidAnalysisTargets` when passing wildcard patterns (e.g., *.txt) to `OrderedFileSpecifier`. A recent change limited our wildcard support strictly to use of * only.
* BUG: Fix `ERR999.UnhandledEngineException: System.IO.FileNotFoundException: Could not find file` when a file name or directory path contains URL-encoded characters.
* BUG: Fix error `ERR997.NoValidAnalysisTargets` when ambiguous file/directory references are provided to `OrderedFileSpecifier`. Previously, the code required an explicit directory separator to be added to the end of a directory path. Now, the code inspects the file system and assumes that a reference to an existing directory was intended by the user (even without a trailing separator).
* BUG: Fixed error `ERR997.NoValidAnalysisTargets | TargetParseError` when processing OPC files by correctly handling programmatic usage and skipping redundant file access when a stream is provided via `EnumeratedArtifact`.
* BUG: Eliminate unhandled `UriFormatException: Invalid URI: The format of the URI could not be determined.` when creating a `ZipArchiveArtifact` with a relative URI.
* BUG: Refactored `MultithreadedCommandBase` to check for empty or oversized artifacts before attempting to load OPC artifacts. This avoids unnecessary processing and improves performance by skipping invalid inputs early.
* NEW: Allow null archive uri in `MultithreadedZipArchiveArtifactProvider` (which indicates that enumerated artifact paths should not include the base archive).
* NEW: Update `LogTargetParseError(IAnalysisContext, Region, string, Exception)` to include optional exception argument to denote code location where parse error occurred.
* NEW: `MultithreadedAnalyzeCommandBase.EnumerateArtifact` now supports scanning into compressed (OPC) files. Initial support file extensions are: `.apk`, `.appx`, `.appxbundle`, `.docx`, `.epub`, `.jar`, `.msix`, `.msixbundle`, `.odp`, `.ods`, `.odt`, `.onepkg`, `.oxps`, `.pkg`, `.pptx`, `.unitypackage`, `.vsix`, `.vsdx`, `.xps`, `.xlsx`, `.zip`.

## **v4.5.4** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/v4.5.4) | [Driver](https://www.nuget.org/packages/Sarif.Driver/v4.5.4) | [Converters](https://www.nuget.org/packages/Sarif.Converters/v4.5.4)  | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/v4.5.4) | [Multitool Library](https://www.nuget.org/packages/Sarif.Multitool.Library/v4.5.4)
* BUG: Fix incorrect base class in rule `ADO2012.ProvideRequiredReportingDescriptorProperties`.

## **v4.5.3** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/v4.5.3) | [Driver](https://www.nuget.org/packages/Sarif.Driver/v4.5.3) | [Converters](https://www.nuget.org/packages/Sarif.Converters/v4.5.3)  | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/v4.5.3) | [Multitool Library](https://www.nuget.org/packages/Sarif.Multitool.Library/v4.5.3)
* BUG: Restructure shared `MessageResourceNames` collections to ensure return of correct error messages.

## **v4.5.2** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/v4.5.2) | [Driver](https://www.nuget.org/packages/Sarif.Driver/v4.5.2) | [Converters](https://www.nuget.org/packages/Sarif.Converters/v4.5.2)  | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/v4.5.2) | [Multitool Library](https://www.nuget.org/packages/Sarif.Multitool.Library/v4.5.2)
* BUG: Update `Skimmer` stack in `Multitool.Library` to support shared `MessageResourceNames` collections between base rules and their derivatives.
* BUG: Fix message strings to always assume {1} is reserved for the rule's service name.
* BUG: Clean up unused resource strings in Multitool.Library.Rules.RuleResources.resx.

## **v4.5.1** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/v4.5.1) | [Driver](https://www.nuget.org/packages/Sarif.Driver/v4.5.1) | [Converters](https://www.nuget.org/packages/Sarif.Converters/v4.5.1)  | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/v4.5.1) | [Multitool Library](https://www.nuget.org/packages/Sarif.Multitool.Library/v4.5.1)
* DEP: Add explicit package references to `Sarif` and `Sarif.Driver` to resolve version conflict build error.
  `System.Diagnostics.Debug` 4.3.0,
  `System.IO.FileSystem.Primitives` 4.3.0,
  `System.Text.Encoding.Extensions` 4.3.0.
* NEW: Expose `MultithreadedAnalyzeCommandBase.BuildDisabledSkimmersSet`, a utility function which extracts a disabled skimmer set from a `TContext`.

## **v4.5.0** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/v4.5.0) | [Driver](https://www.nuget.org/packages/Sarif.Driver/v4.5.0) | [Converters](https://www.nuget.org/packages/Sarif.Converters/v4.5.0)  | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/v4.5.0) | [Multitool Library](https://www.nuget.org/packages/Sarif.Multitool.Library/v4.5.0)
* DEP: Downgrade `System.Text.Encoding.CodePages` from 8.0.0 to 4.3.0 in `Sarif`.
* DEP: Remove explicit versioning for `System.Memory` and `System.Runtime.CompilerServices.Unsafe`.
* DEP: Remove spurious references to `System.Collections.Immutable`.
* DEP: Update `Microsoft.Data.SqlClient` reference from 2.1.2 to 2.1.7 in `WorkItems` and `Sarif.Multitool.Library` to resolve [CVE-2024-0056](https://github.com/advisories/GHSA-98g6-xh36-x2p7).
* DEP: Update `System.Data.SqlClient` reference from 4.8.5 to 4.8.6 in `WorkItems` to resolve [CVE-2024-0056](https://github.com/advisories/GHSA-98g6-xh36-x2p7).
* BUG: Improve `FileEncoding.IsTextualData` method for detecting binary files.
* BUG: Update `Stack.Create` method to populate missing `PhysicalLocation` instances when stack frames reference relative file paths.
* BUG: Fix `UnsupportedOperationException` in `ZipArchiveArtifact`.
* BUG: Fix `MultithreadedAnalyzeCommandBase` to return rich return code with the `--rich-return-code` option.
* NEW: Add `IsBinary` property to `IEnumeratedArtifact` and implement the property in `ZipArchiveArtifact`.
* NEW: Switch to content-based `IsBinary` categorization for `ZipArchiveArtifact`s.
* PRF: Change default `max-file-size-in-kb` parameter to 10 megabytes.
* PRF: Add support for efficiently peeking into non-seekable streams for binary/text categorization.
* NEW: Add a new `--timeout-in-seconds` parameter to `AnalyzeOptionsBase`, which will override the `TimeoutInMilliseconds` property in `AnalyzeContextBase`.
* NEW: `--post-uri` will skip sending the SARIF log to the configured endpoint if the file contains no results or fatal execution errors.
* NEW: Add the following rules:  
  `ADO1011.ReferenceFinalSchema`,  
  `ADO1013.ProvideRequiredSarifLogProperties`,  
  `ADO1014.ProvideRequiredRunProperties`,  
  `ADO1015.ProvideRequiredResultProperties`,  
  `ADO1016.ProvideRequiredLocationProperties`,  
  `ADO1017.ProvideRequiredPhysicalLocationProperties`,  
  `ADO1018.ProvideRequiredToolProperties`,  
  `ADO2012.ProvideRequiredReportingDescriptorProperties`,  
  `GH1011.ReferenceFinalSchema`,  
  `GH1013.ProvideRequiredSarifLogProperties`,  
  `GH1014.ProvideRequiredRunProperties`,  
  `GH1015.ProvideRequiredResultProperties`,  
  `GH1016.ProvideRequiredLocationProperties`,  
  `GH1017.ProvideRequiredPhysicalLocationProperties`,  
  `GH1018.ProvideRequiredToolProperties`,  
  `GH2012.ProvideRequiredReportingDescriptorProperties`.
* NEW: Add a new `--rule-kind` parameter to `AnalyzeOptionsBase`, which specifies rule kinds to run (`Sarif`, `Ghas`, `Ado`). Example: `--rule-kind Ado;Sarif`.

## **v4.4.1** UNRELEASED
* DEP: Update reference to `System.Collections.Immutable` 5.0.0 for `Sarif` and `Sarif.Converters`.
* BUG: Emit `WRN997.OneOrMoreFilesSkippedDueToExceedingSizeLimit` when no valid analysis targets are detected (due to exceeding size limits).
* BUG: Emit `FailureLevel.Note` messages with label `info` (rather than `fail`) in `ConsoleLogger`.

## **v4.4.0** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/v4.4.0) | [Driver](https://www.nuget.org/packages/Sarif.Driver/v4.4.0) | [Converters](https://www.nuget.org/packages/Sarif.Converters/v4.4.0)  | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/v4.4.0) | [Multitool Library](https://www.nuget.org/packages/Sarif.Multitool.Library/v4.4.0)
* DEP: Add reference to `System.Text.Encoding.CodePages` 8.0.0 (to support Windows 1252 code pages in binary vs. text classification).
* DEP: Update `Newtonsoft.Json` reference from 8.0.3 to 9.0.1 to provide `net462` compatibility.
* DEP: Update target framework from `net461` to `net462` in `Sarif` `Sarif.Converters` projects (to allow for use of `System.Text.Encoding.CodePages`).
* DEP: Explicitly add `Azure.Identity` 1.10.2 in `Sarif.Multitool.Library` and `WorkItems` to avoid the vulnerable 1.3.0 package via `Microsoft.Azure.Kusto.Data` 10.0.3 per compliance requirements.
* DEP: Explicitly add `Microsoft.Data.SqlClient` 2.1.2 in `Sarif.Multitool.Library` and `WorkItems` to avoid the vulnerable 2.1.1 package via `Microsoft.Azure.Kusto.Data` 10.0.3 per compliance requirements.
* DEP: Explicitly add `System.Data.SqlClient` 4.8.5 in `WorkItems` to avoid the vulnerable 4.2.2 package via `Microsoft.TeamFoundationServer.Client` 16.170.0 per compliance requirements.
* BRK: `EnumeratedArtifact` now sniffs artifacts to distinguish between textual and binary data. The `Contents` property will be null for binary files (use `Bytes` instead).
* BRK: `MultithreadedZipArchiveArtifactProvider` now distinguishes binary vs. textual data using a hard-coded binary files extensions list. This data will be made configurable in a future change. Current extensions include `.bmp`, `.cer`, `.der`, `.dll`, `.exe`, `.gif`, `.gz`, `.iso`, `.jpe`, `.jpeg`, `.lock`, `.p12`, `.pack`, `.pfx`, `.pkcs12`, `.png`, `.psd`, `.rar`, `.tar`, `.tif`, `.tiff`, `.xcf`, `.zip`.
* NEW: `EnumeratedArtifact` now automatically detects and populates a `Bytes` property for binary files such as executables and certificates.
* NEW: `FileEncoding.IsTextualData` utility can effectively distinguish between binary and textual data.

## **v4.3.7** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/v4.3.7) | [Driver](https://www.nuget.org/packages/Sarif.Driver/v4.3.7) | [Converters](https://www.nuget.org/packages/Sarif.Converters/v4.3.7)  | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/v4.3.7) | [Multitool Library](https://www.nuget.org/packages/Sarif.Multitool.Library/v4.3.7)
* DEP: Updated NewtonSoft.JSON to 8.0.3 in Sarif.Converters for .NET targets later than `netstandard2.0`.
* BUG: Logging improved when work item client is called with invalid work item values.
* NEW: Add `Path.Combine`, `Path.GetDirectoryName` and `Path.GetFileNameWithoutExtension` to `IFileSystem`.

## **v4.3.6** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/v4.3.6) | [Driver](https://www.nuget.org/packages/Sarif.Driver/v4.3.6) | [Converters](https://www.nuget.org/packages/Sarif.Converters/v4.3.6)  | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/v4.3.6) | [Multitool Library](https://www.nuget.org/packages/Sarif.Multitool.Library/v4.3.)
* BUG: Resolve `InvalidOperationException` processing `RuleNotCalled` events.
* BUG: Emit optional data arguments for `RuleNotCalled` events in auto-formatted messages. 
* PRF: Switch file system traversal to pre-order with producer-consumer to accelerate time to scan first artifact.

## **v4.3.5** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/v4.3.5) | [Driver](https://www.nuget.org/packages/Sarif.Driver/v4.3.5) | [Converters](https://www.nuget.org/packages/Sarif.Converters/v4.3.5)  | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/v4.3.5) | [Multitool Library](https://www.nuget.org/packages/Sarif.Multitool.Library/v4.3.)
* BRK: Remove processing of `/u2028` (Unicode line separator) and `/u2029` (Unicode paragraph separator) from `NewLineIndex`.
* BUG: Resolve `KeyNotFoundException: The given key was not present` exception when scanning content that contains Unicode line and paragraph separators (`/u2028` and `/u2029`) when enabling `OptionallyEmittedData.RollingHashPartialFingerprints`. 
* BUG: Fix `Unhandled Exception: System.IO.FileNotFoundException: Could not load file or assembly 'Sarif.Multitool.Library, Version=...` when using net462 version of the Multitool. [#2722](https://github.com/microsoft/sarif-sdk/issues/2722)

## **v4.3.4** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/v4.3.4) | [Driver](https://www.nuget.org/packages/Sarif.Driver/v4.3.4) | [Converters](https://www.nuget.org/packages/Sarif.Converters/v4.3.4)  | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/v4.3.4) | [Multitool Library](https://www.nuget.org/packages/Sarif.Multitool.Library/v4.3.4)
* BUG: Disable certain console outputs (such as reporting of threads count) when `AnalyzeContextBase.Quiet` is set.

## **v4.3.3** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/v4.3.3) | [Driver](https://www.nuget.org/packages/Sarif.Driver/v4.3.3) | [Converters](https://www.nuget.org/packages/Sarif.Converters/v4.3.3)  | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/v4.3.3) | [Multitool Library](https://www.nuget.org/packages/Sarif.Multitool.Library/v4.3.3)
* BUG: Update `dump-events` command to be resilient in cases where the thread id changes between artifact enumeration start/stop event pairs.
* BUG: Resolve trace parsing `InvalidOperationException` by updating `dump-events` command to process `PartitionInfoExtension` session event as we do `PartitionInfoExtensionV2`.

## **v4.3.2** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/v4.3.2) | [Driver](https://www.nuget.org/packages/Sarif.Driver/v4.3.2) | [Converters](https://www.nuget.org/packages/Sarif.Converters/v4.3.2)  | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/v4.3.2) | [Multitool Library](https://www.nuget.org/packages/Sarif.Multitool.Library/v4.3.2)
* BUG: Correct multitool query OR logic [#2709](https://github.com/microsoft/sarif-sdk/issues/2709)

## **v4.3.1** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/v4.3.1) | [Driver](https://www.nuget.org/packages/Sarif.Driver/v4.3.1) | [Converters](https://www.nuget.org/packages/Sarif.Converters/v4.3.1)  | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/v4.3.1) | [Multitool Library](https://www.nuget.org/packages/Sarif.Multitool.Library/v4.3.2)
* BUG: Improve `HdfConverter` to ensure uri data is populated and to provide location and region data property from `SourceLocation`. [#2704](https://github.com/microsoft/sarif-sdk/pull/2704)
* BUG: Correct `run.language` regex in JSON schema. [#2708]https://github.com/microsoft/sarif-sdk/pull/2708
* BUG: Improve `HdfConverter` to set `precision` and `tags` as recommended by GitHub. [#2712](https://github.com/microsoft/sarif-sdk/pull/2712)

## **v4.3.0** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/v4.3.0) | [Driver](https://www.nuget.org/packages/Sarif.Driver/v4.3.0) | [Converters](https://www.nuget.org/packages/Sarif.Converters/v4.3.0) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/v4.3.0) | [Multitool Library](https://www.nuget.org/packages/Sarif.Multitool.Library/v4.3.0)
* BUG: Resolve `NullReferenceException` retrieving `MultithreadedZipArchiveArtifactProvider.SizeInBytes` after content have been faulted in.
* BUG: Improve HDF->SARIF conversion to properly map various properties (e.g., `kind`, `level`, `rank`) and generally prepare the converted SARIF for ingestion to [GitHub Advanced Security](https://docs.github.com/en/code-security/code-scanning/integrating-with-code-scanning/sarif-support-for-code-scanning).

## **v4.2.1** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/4.2.1) | [Driver](https://www.nuget.org/packages/Sarif.Driver/4.2.1) | [Converters](https://www.nuget.org/packages/Sarif.Converters/4.2.1) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/4.2.1) | [Multitool Library](https://www.nuget.org/packages/Sarif.Multitool.Library/4.2.1)
* BUG: Resolve `NotSupportedException` thrown (on .NET 4.8 and earlier) on accessing `DeflateStream.Length` from `MultithreadedZipArchiveArtifactProvider.SizeInBytes` property. 

## **v4.2.0** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/4.2.0) | [Driver](https://www.nuget.org/packages/Sarif.Driver/4.2.0) | [Converters](https://www.nuget.org/packages/Sarif.Converters/4.2.0) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/4.2.0) | [Multitool Library](https://www.nuget.org/packages/Sarif.Multitool.Library/4.2.0)
* BRK: Change `ArtifactProvicer.SizeInBytes` property type from `ulong` to `long`. [#2675](https://github.com/microsoft/sarif-sdk/pull/2675)
* BRK: Update `SarifLog.Post(Uri, StreamWriter, HttpClient)` return value to `HttpResponseMessage` (to make returned correlation id and error messages available). [#2672](https://github.com/microsoft/sarif-sdk/pull/2672)
* BRK: `RuntimeConditions` now of type `long` to permit more flag values. Many literal values have changed for individual members. [#2660](https://github.com/microsoft/sarif-sdk/pull/2660)
* BRK: `RuntimeConditions.OneOrMoreFilesSkippedDueToSize` renamed to `OneOrMoreFilesSkippedDueToExceedingSizeLimits`. [#2660](https://github.com/microsoft/sarif-sdk/pull/2660)
* BRK: `Notes.LogFileSkippedDueToSize` renamed to `LogFileExceedingSizeLimitSkipped`. [#2660](https://github.com/microsoft/sarif-sdk/pull/2660)
* BRK: Command-line argument `automationGuid` renamed to `automation-guid`. [#2647](https://github.com/microsoft/sarif-sdk/pull/2647)
* BRK: Command-line argument `automationId` renamed to `automation-id`. [#2647](https://github.com/microsoft/sarif-sdk/pull/2647)
* BRK: Update `AnalyzeOptionsBase` `Quiet`, `Recurse`, `LogEnvironment`, and `RichReturnCode` properties to bool? type. [#2644](https://github.com/microsoft/sarif-sdk/pull/2644)
* BRK: Rename `Errors.LogExceptionCreatingLogFile` to `Errors.LogExceptionCreatingOutputFile` to reflect its general purpose. [#2643](https://github.com/microsoft/sarif-sdk/pull/2643)
* BRK: Add `IAnalysisContext.FileRegionsCache` property. Used for data sharing across analysis phases. [#2642](https://github.com/microsoft/sarif-sdk/pull/2642)
* BRK: Remove `FileRegionsCache.Instance` singleton object. Analysis should always prefer context file region context instead. [#2642](https://github.com/microsoft/sarif-sdk/pull/2642)
* BRK: `fileRegionsCache` parameter is now required for the `InsertOptionalDataVisitor`. [#2642](https://github.com/microsoft/sarif-sdk/pull/2642)
* BRK: Add `IAnalysisLogger.TargetAnalysisComplete` method. [#2637](https://github.com/microsoft/sarif-sdk/pull/2637)
* BRK: Remove unused `quiet` parameter from `SarifLogger`. [#2639]https://github.com/microsoft/sarif-sdk/pull/2639
* BRK: Remove `ComputeHashData` and `AnalysisTargetToHashDataMap` properties from `SarifLogger` (in preference of new `fileRegionsCache` parameter. [#2639](https://github.com/microsoft/sarif-sdk/pull/2639)
* BRK: Eliminate proactive hashing of artifacts in `SarifLogger` constructor when `OptionallyEmittedData.Hashes` is specified. [#2639](https://github.com/microsoft/sarif-sdk/pull/2639)
* BUG: Provider better size return values for in-memory `EnumeratedArtifact` instances. [#2674](https://github.com/microsoft/sarif-sdk/pull/2674)
* BUG: Fixed `ERR999.UnhandledEngineException: System.InvalidOperationException: This operation is not supported for a relative URI` when running in Linux with files skipped due to zero byte size. [#2664](https://github.com/microsoft/sarif-sdk/pull/2664)
* BUG: Properly report skipping empty files (rather than reporting file was skipped due to exceeding size limits). [#2660](https://github.com/microsoft/sarif-sdk/pull/2660)
* BUG: Update user messages and code comments that refer to `--force` (replaced by `--log ForceOverwrite`). [#2656](https://github.com/microsoft/sarif-sdk/pull/2656)
* BUG: Handle return code 422 `UnprocessableEntity` when validating that log file POST endpoint is available. [#2656](https://github.com/microsoft/sarif-sdk/pull/2656)
* BUG: Eliminate erroneous `Posted log file successfully` message when context `PostUri` is non-null but empty. [#2655](https://github.com/microsoft/sarif-sdk/pull/2655)
* BUG: Resolves `IOException` raised by calling `FileSystem.ReadAllText` on file locked for write (but not read). [#2655](https://github.com/microsoft/sarif-sdk/pull/2655)
* BUG: Correct `toolComponent.language` regex in JSON schema. [#2653]https://github.com/microsoft/sarif-sdk/pull/2653
* BUG: Generate `IAnalysisLogger.AnalyzingTarget` callbacks from `MulthreadedAnalyzeCommandBase`. [#2637](https://github.com/microsoft/sarif-sdk/pull/2637)
* BUG: Persist `fileRegionsCache` parameter in `SarifLogger` to support retrieving hash data. [#2639](https://github.com/microsoft/sarif-sdk/pull/2639)
* BUG: Allow override of `FailureLevels` and `ResultKinds` in context objects. [#2639](https://github.com/microsoft/sarif-sdk/pull/2639)
* NEW: Add general `Notes.LogFileSkipped` notification mechanism for any skipped files. [#2675](https://github.com/microsoft/sarif-sdk/pull/2675)
* NEW: Add 50K files to analysis channel (rather than previous value of 25k). Smooths performance analyzing many small artifacts. [#2674](https://github.com/microsoft/sarif-sdk/pull/2674)
* NEW: Provide new ETW telemetry for runtime behavior, provider `SarifDriver`, guid `c84480b4-a77f-421f-8a11-48210c1724d4`. https://github.com/microsoft/sarif-sdk/pull/2668
* NEW: Provide convenience enumerator at the `SarifLog` level that iterates over all results in all runs in the log. [#2660](https://github.com/microsoft/sarif-sdk/pull/2660)
* NEW: Provide `Notes.LogEmptyFileSkipped` helper for reporting zero-byte files skipped at scan time. [#2660](https://github.com/microsoft/sarif-sdk/pull/2660)
* NEW: Add `MemoryStreamSarifLogger` (for in-memory SARIF generation). [#2655](https://github.com/microsoft/sarif-sdk/pull/2655)
* NEW: Add `AnalyzeContext.VersionControlProvenance` property. [#2646](https://github.com/microsoft/sarif-sdk/pull/2646)
* NEW: Add `DefaultTraces.ResultsSummary` property that drives naive results summary in console logger. [#2643](https://github.com/microsoft/sarif-sdk/pull/2643)
* NEW: Prove `AnalyzeContextBase.Inline` helper. [#2643](https://github.com/microsoft/sarif-sdk/pull/2643)
* NEW: `SarifLogger.FileRegionsCache` property added (to support sharing this instance with context and other classes). [#2642](https://github.com/microsoft/sarif-sdk/pull/2642)
* NEW: `MultithreadedAnalyzeCommandBase.Tool` is now public to support in-memory analysis (and logging) of targets. [#2639](https://github.com/microsoft/sarif-sdk/pull/2639)
* NEW: Add `DefaultTraces.TargetsScanned` which is used by `ConsoleLogger` to emit target start and stop analysis messages. [#2637](https://github.com/microsoft/sarif-sdk/pull/2637)
* NEW: Update `FileRegionsCache` to retrieve cached newline indices and hash data via `GetNewLineIndex` and `GetHashData` methods. [#2639](https://github.com/microsoft/sarif-sdk/pull/2639)

## **v4.1.0** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/4.1.0) | [Driver](https://www.nuget.org/packages/Sarif.Driver/4.1.0) | [Converters](https://www.nuget.org/packages/Sarif.Converters/4.1.0) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/4.1.0) | [Multitool Library](https://www.nuget.org/packages/Sarif.Multitool.Library/4.1.0)
* BRK: `MultithreadedAnalyzeCommandBase` IDispose implementation now manages logging dispose. Be sure to call `base.Dispose()` in any derived type implementations. [#2614](https://github.com/microsoft/sarif-sdk/pull/2614)
* BRK: Eliminate `MulthreadedAnalyzeCommandBase.EngineException` and `IAnalysisContext.RuntimeException` properties in favor of `IAnalysisContext.RuntimeExceptions`. [#2627](https://github.com/microsoft/sarif-sdk/pull/2627)
* BRK: Rename `LogFilePersistenceOptions` to `FilePersistenceOptions` (due to its general applicability in other file persistence contexts other than output logs).[#2625](https://github.com/microsoft/sarif-sdk/pull/2625)
* BRK: Many breaking changes in `IAnalysisContext` and `AnalyzeContextBase`. [#2625](https://github.com/microsoft/sarif-sdk/pull/2625)
* BUG: In `HDFConverter` if `code_desc` is empty, use `desc` as the SARIF `message`. [#2632](https://github.com/microsoft/sarif-sdk/pull/2632)
* BUG: Store `HDFConverter` `desc` in SARIF's `FullDescription`, not `ShortDescription`. [#2634](https://github.com/microsoft/sarif-sdk/pull/2634)
* BUG: Eliminate creation of extremely large context region snippets (now always restricted to 512 chars). https://github.com/microsoft/sarif-sdk/pull/2629
* BUG: Eliminate per-context allocations contributing to unnecessary memory use. [#2625](https://github.com/microsoft/sarif-sdk/pull/2625)
* NEW: Rewrite  `MultithreadedAnalyzeCommandBase` pipeline to allow for timeout, cancellation, and better API-driven use. [#2625](https://github.com/microsoft/sarif-sdk/pull/2625)
* NEW: Move large amounts of scan data to the context object, to streamline pipeline and allow for XML-driven configuration. [#2625](https://github.com/microsoft/sarif-sdk/pull/2625)
* NEW: Switch file processing to an `ArtifactProvider` model where enumerated artifacts consist of URI and optional content. [#2625](https://github.com/microsoft/sarif-sdk/pull/2625)
* NEW: Add new `FailureLevelSet` and `ResultKindSet` types that are compatible with XML-based configuration. [#2625](https://github.com/microsoft/sarif-sdk/pull/2625)
* NEW: Add `PeakWorkingSet` to `--trace` command to report maximum working set value during analysis. [#2619](https://github.com/microsoft/sarif-sdk/pull/2619)
* NEW: Add `ArtifactProvider` for simple artifact enumeration. Add single-threaded and thread-safe classes for enumerating zip archives. [#2630](hhttps://github.com/microsoft/sarif-sdk/pull/2630)

## **v4.0.0** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/4.0.0) | [Driver](https://www.nuget.org/packages/Sarif.Driver/4.0.0) | [Converters](https://www.nuget.org/packages/Sarif.Converters/4.0.0) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/4.0.0) | [Multitool Library](https://www.nuget.org/packages/Sarif.Multitool.Library/4.0.0)
* BRK: `SarifLogger` no longer allows providing a `Tool` instance. Use the `run` parameter instead (and populate it with any custom `Tool` object). [#2614](https://github.com/microsoft/sarif-sdk/pull/2614)
* BRK: `SarifLogger` updates version details differently. [#2611](https://github.com/microsoft/sarif-sdk/pull/2611)
* BRK: Add `ToolComponent` argument to `IAnalysisLogger.Log(ReportingDescriptor, Result)` method. [#2611](https://github.com/microsoft/sarif-sdk/pull/2611)
* BRK: Rename `--normalize-for-github` argument to `--normalize-for-ghas` for `convert` command and mark `--normalize-for-github` as obsolete. [#2581](https://github.com/microsoft/sarif-sdk/pull/2581)
* BRK: Update `IAnalysisContext.LogToolNotification` method to add `ReportingDescriptor` parameter. This is required in order to populated `AssociatedRule` data in `Notification` instances. The new method has an option value of null for the `associatedRule` parameter to maximize build compatibility. [#2604](https://github.com/microsoft/sarif-sdk/pull/2604)
* BRK: Correct casing of `LogMissingreportingConfiguration` helper to `LogMissingReportingConfiguration`. [#2599](https://github.com/microsoft/sarif-sdk/pull/2599)
* BRK: Change type of `MaxFileSizeInKilobytes` from int to long in `IAnalysisContext` and other classes.  [#2599](https://github.com/microsoft/sarif-sdk/pull/2599)
* BRK: For `Guid` properties defined in SARIF spec, updated Json schema to use `uuid`, and updated C# object model to use `Guid?` instead of `string`. [#2555](https://github.com/microsoft/sarif-sdk/pull/2555)
* BRK: Mark `AnalyzeCommandBase` as obsolete. This type will be removed in the next significant update.  [#2599](https://github.com/microsoft/sarif-sdk/pull/2599)
* BRK: `LogUnhandledEngineException` no longer has a return value (and updates the `RuntimeErrors` context property directly as other helpers do).  [#2599](https://github.com/microsoft/sarif-sdk/pull/2599)
* BUG: Populate missing context region data for small, single-line scan targets. [#2616](https://github.com/microsoft/sarif-sdk/pull/2616)
* BUG: Increase parallelism in `MultithreadedAnalyzeCommandBase` by correcting task creation. []#2618](https://github.com/microsoft/sarif-sdk/pull/2618)
* BUG: Resolve hangs due to unhandled exceptions during multithreaded analysis file enumeration phase.  [#2599](https://github.com/microsoft/sarif-sdk/pull/2599)
* BUG: Resolve hangs due to unhandled exceptions during multithreaded analysis file hashing phase.  [#2600](https://github.com/microsoft/sarif-sdk/pull/2600)
* BUG: Another attempt to resolve 'InvalidOperationException' with message `Collection was modified; enumeration operation may not execute` in `MultithreadedAnalyzeCommandBase`, raised when analyzing with the `--hashes` switch. [#2459](https://github.com/microsoft/sarif-sdk/pull/2549). There was a previous attempt to fix this in [#2447](https://github.com/microsoft/sarif-sdk/pull/2447).
* BUG: Resolve issue where `match-results-forward` command fails to generate VersionControlDetails data. [#2487](https://github.com/microsoft/sarif-sdk/pull/2487)
* BUG: Remove duplicated rule definitions when executing `match-results-forward` commands for results with sub-rule ids. [#2486](https://github.com/microsoft/sarif-sdk/pull/2486)
* BUG: Update `merge` command to properly produce runs by tool and version when passed the `--merge-runs` argument. [#2488](https://github.com/microsoft/sarif-sdk/pull/2488)
* BUG: Eliminate `IOException` and `DirectoryNotFoundException` exceptions thrown by `merge` command when splitting by rule (due to invalid file characters in rule ids). [#2513](https://github.com/microsoft/sarif-sdk/pull/2513)
* BUG: Fix classes inside NotYetAutoGenerated folder missing `virtual` keyword for public methods and properties, by regenerate and manually sync the changes. [#2537](https://github.com/microsoft/sarif-sdk/pull/2537)
* BUG: MSBuild Converter now accepts case insensitive keywords and supports PackageValidator msbuild log output. [#2579](https://github.com/microsoft/sarif-sdk/pull/2579)
* BUG: Eliminate `NullReferenceException` when file hashing fails (due to file locked or other errors reading the file). [#2596](https://github.com/microsoft/sarif-sdk/pull/2596)
* NEW: Provide `PluginDriver` property (`AdditionalOptionsProvider`) that allows additional options to be exported (typically for command-line arguments).  [#2599](https://github.com/microsoft/sarif-sdk/pull/2599)
* NEW: Provide `LogFileSkippedDueToSize` that fires a warning notification if any file is skipped due to exceeding size threshold. [#2599](https://github.com/microsoft/sarif-sdk/pull/2599)
* NEW: Provide overridable `ShouldEnqueue` predicate method to filter files from driver processing.  [#2599](https://github.com/microsoft/sarif-sdk/pull/2599)
* NEW: Provide overridable `ShouldComputeHashes` predicate method to prevent files from hashing.  [#2601](https://github.com/microsoft/sarif-sdk/pull/2601)
* NEW: Allow external set of `MaxFileSizeInKilobytes`, which will allow SDK users to change the value. (Default value is 1024) [#2578](https://github.com/microsoft/sarif-sdk/pull/2578)
* NEW: Add a Github validation rule `GH1007`, which requires flattened result message so GHAS code scanning can ingest the log. [#2580](https://github.com/microsoft/sarif-sdk/issues/2580)
* NEW: Provide mechanism to populate `SarifLogger` with a `FileRegionsCache` instance.
* NEW: Allow initialization of file regions cache in `InsertOptionalDataVisitor` (previously initialized exclusively from `FileRegionsCache.Instance`).
* NEW: Provide 'RuleScanTime` trace and emitted timing data. Provide `ScanExecution` trace with no utilization.
* NEW: Populate associated rule data in `LogToolNotification` as called from `SarifLogger`. [#2604](https://github.com/microsoft/sarif-sdk/pull/2604)
* NEW: Add `--normalize-for-ghas` argument to the `rewrite` command to ensure rewritten SARIF is compatible with GitHub Advanced Security (GHAS) ingestion requirements. [#2581](https://github.com/microsoft/sarif-sdk/pull/2581)
* NEW: Allow per-line rolling (partial) hash computation for a file. [#2605](https://github.com/microsoft/sarif-sdk/pull/2605)
* NEW: `SarifLogger` now supports extensions rules data when logging (by providing a `ToolComponent` instance to the result logging method). [#2661](https://github.com/microsoft/sarif-sdk/pull/2611)
* NEW: `SarifLogger` provides a `ComputeHashData` callback to provide hash data for in-memory scan targets. [#2614](https://github.com/microsoft/sarif-sdk/pull/2614)
* NEW: Provide	`HashUtilities.ComputeHashes(Stream)` and `ComputeHashesForText(string) helpers. [#2614](https://github.com/microsoft/sarif-sdk/pull/2614)

## **v3.1.0** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/3.1.0) | [Driver](https://www.nuget.org/packages/Sarif.Driver/3.1.0) | [Converters](https://www.nuget.org/packages/Sarif.Converters/3.1.0) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/3.1.0) | [Multitool Library](https://www.nuget.org/packages/Sarif.Multitool.Library/3.1.0)
* BUG: Loosen `System.Collections.Immutable` minimum version requirement to 1.5.0. [#2504](https://github.com/microsoft/sarif-sdk/pull/2533)

## **v3.0.0** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/3.0.0) | [Driver](https://www.nuget.org/packages/Sarif.Driver/3.0.0) | [Converters](https://www.nuget.org/packages/Sarif.Converters/3.0.0) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/3.0.0) | [Multitool Library](https://www.nuget.org/packages/Sarif.Multitool.Library/3.0.0)
* BUG: Loosen Newtonsoft.JSON minimum version requirement to 6.0.8 (for .NET framework) or 9.0.1 (for all other compilations) for Sarif.Sdk. Sarif.Converts requires 8.0.1, minimally, for .NET framework compilations.
* BUG: Broaden set of supported .NET frameworks for compatibility reasons. Sarif.Sdk, Sarif.Driver and Sarif.WorkItems requires net461.

## **v2.4.16** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/2.4.16) | [Driver](https://www.nuget.org/packages/Sarif.Driver/2.4.16) | [Converters](https://www.nuget.org/packages/Sarif.Converters/2.4.16) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/2.4.16) | [Multitool Library](https://www.nuget.org/packages/Sarif.Multitool.Library/2.4.16)
* BRK: SARIF now requires Newtonsoft.JSON 13.0.1. Updating [Newtonsoft.Json](https://www.nuget.org/packages/Newtonsoft.Json/13.0.1) to v13.0.1, [Microsoft.Json.Schema](https://www.nuget.org/packages/Microsoft.Json.Schema) to v1.1.5, [Microsoft.Json.Pointer](https://www.nuget.org/packages/Microsoft.Json.Pointer) to v1.1.5, [Microsoft.Azure.Kusto.Data](https://www.nuget.org/packages/Microsoft.Azure.Kusto.Data) to v10.0.3, [Microsoft.NET.Test.Sdk](https://www.nuget.org/packages/Microsoft.NET.Test.Sdk/17.4.0-preview-20220707-01) to v17.4.0-preview-20220707-01, [Microsoft.Extensions.Logging.ApplicationInsights](https://www.nuget.org/packages/Microsoft.Extensions.Logging.ApplicationInsights/2.20.0) to v.2.20.0, [Microsoft.TeamFoundationServer.Client](https://www.nuget.org/packages/Microsoft.TeamFoundationServer.Client/16.170.0) to v.16.170.0, [Microsoft.Coyote](https://www.nuget.org/packages/Microsoft.Coyote) to v.1.5.8 and [Microsoft.Coyote.Test](https://www.nuget.org/packages/Microsoft.Coyote.Test) to v.1.5.8 in response to [Advisory: Improper Handling of Exceptional Conditions in Newtonsoft.Json](https://github.com/advisories/GHSA-5crp-9r3c-p9vr). [#2504](https://github.com/microsoft/sarif-sdk/pull/2504)
* BUG: Fix false positive for `SARIF1002.UrisMustBeValid` for file URIs that omit the `authority`. [#2501](https://github.com/microsoft/sarif-sdk/pull/2501)
* NEW: Add `max-file-size-in-kb` argument that allows filtering scan targets by file size. [#2494](https://github.com/microsoft/sarif-sdk/pull/2494)

## **v2.4.15** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/2.4.15) | [Driver](https://www.nuget.org/packages/Sarif.Driver/2.4.15) | [Converters](https://www.nuget.org/packages/Sarif.Converters/2.4.15) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/2.4.15) | [Multitool Library](https://www.nuget.org/packages/Sarif.Multitool.Library/2.4.15)
* BUG: Fix `ArgumentNullException` when `PropertiesDictionary` is instantiated with a null comparer. [#2482](https://github.com/microsoft/sarif-sdk/pull/2482)
* BUG: Fix `UnhandledEngineException` when target path does not exist for multithreaded application by validating directories as is done for singlethreaded analysis. [#2461](https://github.com/microsoft/sarif-sdk/pull/2461)

## **v2.4.14** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/2.4.14) | [Driver](https://www.nuget.org/packages/Sarif.Driver/2.4.14) | [Converters](https://www.nuget.org/packages/Sarif.Converters/2.4.14) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/2.4.14) | [Multitool Library](https://www.nuget.org/packages/Sarif.Multitool.Library/2.4.14)
* BRK: `Id` property of `Location` changed from `int`(32bit) to `BigInteger`(unlimited) to fix `Newtonsoft.Json.JsonReaderException: JSON integer XXXXX is too large or small for an Int32.` [#2463](https://github.com/microsoft/sarif-sdk/pull/2463)
* BUG: Eliminate dispose of stream and `StreamWriter` arguments passed to `SarifLog.Save` helpers. This would result in `ObjectDisposedException` being raised on attempt to access streams after save.

## **v2.4.13** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/2.4.13) | [Driver](https://www.nuget.org/packages/Sarif.Driver/2.4.13) | [Converters](https://www.nuget.org/packages/Sarif.Converters/2.4.13) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/2.4.13) | [Multitool Library](https://www.nuget.org/packages/Sarif.Multitool.Library/2.4.13)
* BRK: `AnalyzeCommandBase` previously persisted all scan target artifacts to SARIF logs rather than only persisting artifacts referenced by an analysis result, when an option to persist hashes, text file or binary information was set. `MultithreadedAnalyzeCommandBase` previously persisted all scan targets artifacts to SARIF logs in cases when hash insertion was eenabled rather than only persisting artifacts referenced by an analysis result. [#2433](https://github.com/microsoft/sarif-sdk/pull/2433)
* BRK: Fix `InvalidOperationException` when using PropertiesDictionary in a multithreaded application, and remove `[Serializable]` from it. Now use of BinaryFormatter on it will result in `SerializationException`: Type `PropertiesDictionary` is not marked as serializable. [#2415](https://github.com/microsoft/sarif-sdk/pull/2415)
* BRK: `SarifLogger` now emits an artifacts table entry if `artifactLocation` is not null for tool configuration and tool execution notifications. [#2437](https://github.com/microsoft/sarif-sdk/pull/2437)
* BUG: Adjust Json Serialization property order for ReportingDescriptor and skip emit empty AutomationDetails node. [#2420](https://github.com/microsoft/sarif-sdk/pull/2420)
* BUG: Fix `ArgumentException` when `--recurse` is enabled and two file target specifiers generates the same file path. [#2438](https://github.com/microsoft/sarif-sdk/pull/2438)
* BUG: Fix 'InvalidOperationException' with message `Collection was modified; enumeration operation may not execute` in `MultithreadedAnalyzeCommandBase`, which is raised when analyzing with the `--hashes` switch. [#2447](https://github.com/microsoft/sarif-sdk/pull/2447)
* BUG: Fix `Merge` command produces empty SARIF file in Linux when providing file name only without path. [#2408](https://github.com/microsoft/sarif-sdk/pull/2408)
* BUG: Fix `NullReferenceException` when filing work item with a SARIF file which has no filable results. [#2412](https://github.com/microsoft/sarif-sdk/pull/2412)
* BUG: Fix missing `endLine` and `endColumn` properties and remove vulnerable packages for ESLint SARIF formatter. [#2458](https://github.com/microsoft/sarif-sdk/pull/2458)
* NEW: Add `--sort-results` argument to the `rewrite` command to get sorted SARIF results. [#2422](https://github.com/microsoft/sarif-sdk/pull/2422)

## **v2.4.12** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/2.4.12) | [Driver](https://www.nuget.org/packages/Sarif.Driver/2.4.12) | [Converters](https://www.nuget.org/packages/Sarif.Converters/2.4.12) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/2.4.12) | [Multitool Library](https://www.nuget.org/packages/Sarif.Multitool.Library/2.4.12)
* BUG: Fix number of results when filing work item. [#2391](https://github.com/microsoft/sarif-sdk/pull/2391)
* BUG: Fix `TryIsSuppressed` logic. [#2395](https://github.com/microsoft/sarif-sdk/pull/2395)
* NEW: Add `suppress` command to multitool. [#2394](https://github.com/microsoft/sarif-sdk/pull/2394)
* NEW: `MultithreadCommandBase` will use cache when hashing is enabled. [#2388](https://github.com/microsoft/sarif-sdk/pull/2388)
* NEW: Flow suppressions when baselining. [#2390](https://github.com/microsoft/sarif-sdk/pull/2390)

## **v2.4.11** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/2.4.11) | [Driver](https://www.nuget.org/packages/Sarif.Driver/2.4.11) | [Converters](https://www.nuget.org/packages/Sarif.Converters/2.4.11) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/2.4.11) | [Multitool Library](https://www.nuget.org/packages/Sarif.Multitool.Library/2.4.11)
* BUG: Fix partitioning visitor log duplication. [#2369](https://github.com/microsoft/sarif-sdk/pull/2369)
* NEW: Add `baseline` argument in `AnalyzeCommandBase` classes. [#2371](https://github.com/microsoft/sarif-sdk/pull/2371)
* NEW: Clang-Tidy converter will also accept console output log. [#2373](https://github.com/microsoft/sarif-sdk/pull/2373)

## **v2.4.10** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/2.4.10) | [Driver](https://www.nuget.org/packages/Sarif.Driver/2.4.10) | [Converters](https://www.nuget.org/packages/Sarif.Converters/2.4.10) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/2.4.10) | [Multitool Library](https://www.nuget.org/packages/Sarif.Multitool.Library/2.4.10)
* NEW: Add Clang-Tidy converter. [#2367](https://github.com/microsoft/sarif-sdk/pull/2367)

## **v2.4.9** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/2.4.9) | [Driver](https://www.nuget.org/packages/Sarif.Driver/2.4.9) | [Converters](https://www.nuget.org/packages/Sarif.Converters/2.4.9) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/2.4.9) | [Multitool Library](https://www.nuget.org/packages/Sarif.Multitool.Library/2.4.9)

* NEW: Report inner exception details if available. [#2357](https://github.com/microsoft/sarif-sdk/pull/2357)
* NEW: Add support for git blame. [#2358](https://github.com/microsoft/sarif-sdk/pull/2358)

## **v2.4.8** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/2.4.8) | [Driver](https://www.nuget.org/packages/Sarif.Driver/2.4.8) | [Converters](https://www.nuget.org/packages/Sarif.Converters/2.4.8) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/2.4.8) | [Multitool Library](https://www.nuget.org/packages/Sarif.Multitool.Library/2.4.8)

* BUG: Fix `file-work-item` baselining. [#2344](https://github.com/microsoft/sarif-sdk/pull/2344)
* BUG: Fix `FileRegionsCache` context region construction. [#2348](https://github.com/microsoft/sarif-sdk/pull/2348)

## **v2.4.7** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/2.4.7) | [Driver](https://www.nuget.org/packages/Sarif.Driver/2.4.7) | [Converters](https://www.nuget.org/packages/Sarif.Converters/2.4.7) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/2.4.7) | [Multitool Library](https://www.nuget.org/packages/Sarif.Multitool.Library/2.4.7)

* BUG: Fix `SubId` handling in `CachingLogger`. [#2334](https://github.com/microsoft/sarif-sdk/pull/2334)
* NEW: Add Hdf converter. [#2340](https://github.com/microsoft/sarif-sdk/pull/2340)
* BUG: Fix max result ingestion from `GitHubIngestionVisitor`. [#2341](https://github.com/microsoft/sarif-sdk/pull/2341)

## **v2.4.6** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/2.4.6) | [Driver](https://www.nuget.org/packages/Sarif.Driver/2.4.6) | [Converters](https://www.nuget.org/packages/Sarif.Converters/2.4.6) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/2.4.6) | [Multitool Library](https://www.nuget.org/packages/Sarif.Multitool.Library/2.4.6)

* NEW: Add CWE relationship in FlawFinder converter. [#2332](https://github.com/microsoft/sarif-sdk/pull/2332)
* NEW: Add `ResultLevelKind` which will handle `FailureLevel` and `ResultKind`. [#2331](https://github.com/microsoft/sarif-sdk/pull/2331)
* BUG: Fix `GitHelper` logic. [#2327](https://github.com/microsoft/sarif-sdk/pull/2327)

## **v2.4.5** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/2.4.5) | [Driver](https://www.nuget.org/packages/Sarif.Driver/2.4.5) | [Converters](https://www.nuget.org/packages/Sarif.Converters/2.4.5) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/2.4.5) | [Multitool Library](https://www.nuget.org/packages/Sarif.Multitool.Library/2.4.5)

* BUG: Fix `FileRegionsCache` logic. [#2309](https://github.com/microsoft/sarif-sdk/pull/2309)

## **v2.4.4** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/2.4.4) | [Driver](https://www.nuget.org/packages/Sarif.Driver/2.4.4) | [Converters](https://www.nuget.org/packages/Sarif.Converters/2.4.4) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/2.4.4) | [Multitool Library](https://www.nuget.org/packages/Sarif.Multitool.Library/2.4.4)

* BUG: Fix performance issue in `CachingLogger`. [#2301](https://github.com/microsoft/sarif-sdk/pull/2301)
* BUG: Fix context dispose while analyzing. [#2303](https://github.com/microsoft/sarif-sdk/pull/2303)
* BUG: Fix export json configuration. [#2305](https://github.com/microsoft/sarif-sdk/pull/2305)
* BUG: Fix thread issues while using `Cache`. [#2306](https://github.com/microsoft/sarif-sdk/pull/2306)

## **v2.4.3** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/2.4.3) | [Driver](https://www.nuget.org/packages/Sarif.Driver/2.4.3) | [Converters](https://www.nuget.org/packages/Sarif.Converters/2.4.3) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/2.4.3) | [Multitool Library](https://www.nuget.org/packages/Sarif.Multitool.Library/2.4.3)

* BUG: Fix issue when executing sarif.multitool. [#2298](https://github.com/microsoft/sarif-sdk/pull/2298)

## **v2.4.2** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/2.4.2) | [Driver](https://www.nuget.org/packages/Sarif.Driver/2.4.2) | [Converters](https://www.nuget.org/packages/Sarif.Converters/2.4.2) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/2.4.2) | [Multitool Library](https://www.nuget.org/packages/Sarif.Multitool.Library/2.4.2)

* NEW: `ConstructMultilineContextSnippet` will retrieve a few character after/before to prevent entire file when the file is one line only. [#2288](https://github.com/microsoft/sarif-sdk/pull/2288)
* NEW: `baseliner` will consider `locations`. [2290](https://github.com/microsoft/sarif-sdk/pull/2290)
* BUG: Fix AzureDevOps title maxLength. [#2292](https://github.com/microsoft/sarif-sdk/pull/2292)
* NEW: Add `PerFingerprint` and `PerPropertyBagProperty` splitting for `file-work-items` command. [#2293](https://github.com/microsoft/sarif-sdk/pull/2293)
* NEW: Add `kusto` command in Sarif.Multitool. [#2296](https://github.com/microsoft/sarif-sdk/pull/2296)

## **v2.4.1** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/2.4.1) | [Driver](https://www.nuget.org/packages/Sarif.Driver/2.4.1) | [Converters](https://www.nuget.org/packages/Sarif.Converters/2.4.1) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/2.4.1) | [Multitool Library](https://www.nuget.org/packages/Sarif.Multitool.Library/2.4.1)

* BRK: Move `transform` functionality into `rewrite` and delete redundant `transform` command. [#2252](https://github.com/microsoft/sarif-sdk/pull/2252)
* NEW: kind, level, insert, and remove options can now be added to from environment variables. [#2273](https://github.com/microsoft/sarif-sdk/pull/2273)
* NEW: `Merge` command will de-duplicate results. [#2280](https://github.com/microsoft/sarif-sdk/pull/2280)
* NEW: `Merge` command will merge artifacts. [#2285](https://github.com/microsoft/sarif-sdk/pull/2285)

## **v2.4.0** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/2.4.0) | [Driver](https://www.nuget.org/packages/Sarif.Driver/2.4.0) | [Converters](https://www.nuget.org/packages/Sarif.Converters/2.4.0) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/2.4.0) | [Multitool Library](https://www.nuget.org/packages/Sarif.Multitool.Library/2.4.0)

* BRK: Entirely remove `verbose` whose fuctionality has been replaced by `--level` and `--kind`. [#2241](https://github.com/microsoft/sarif-sdk/pull/2241)
* BRK: Rename `LoggingOptions` to `LogFilePersistenceOptions`. [#2241](https://github.com/microsoft/sarif-sdk/pull/2241)
* NEW: `--quiet` will now suppress all console messages except for errors. [#2241](https://github.com/microsoft/sarif-sdk/pull/2241)
* BUG: Fix NullReference in `SARIF1012.MessageArgumentsMustBeConsistentWithRule` rule validation [#2254]. (<https://github.com/microsoft/sarif-sdk/pull/2254>)
* BRK: Rename `--plug-in` to `--plugin`. [#2264](https://github.com/microsoft/sarif-sdk/pull/2264)
* NEW: Pass `--plugin` to load more binaries to analyze or export data. [#2264](https://github.com/microsoft/sarif-sdk/pull/2264)

## **v2.3.18** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/2.3.18) | [Driver](https://www.nuget.org/packages/Sarif.Driver/2.3.18) | [Converters](https://www.nuget.org/packages/Sarif.Converters/2.3.18) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/2.3.18) | [Multitool Library](https://www.nuget.org/packages/Sarif.Multitool.Library/2.3.18)

* NEW: Relax GH1005. [#2248](https://github.com/microsoft/sarif-sdk/pull/2248)

## **v2.3.17** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/2.3.17) | [Driver](https://www.nuget.org/packages/Sarif.Driver/2.3.17) | [Converters](https://www.nuget.org/packages/Sarif.Converters/2.3.17) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/2.3.17) | [Multitool Library](https://www.nuget.org/packages/Sarif.Multitool.Library/2.3.17)

* BRK: Move `CommandBase` class from `Multitool.Library` assembly to `Driver`. [#2238](https://github.com/microsoft/sarif-sdk/pull/2238)
* NEW: Argument `VersionControlDetails` for `OptionallyEmittedData` in a analysis command will fill `VersionControlProvenance`. [#2237](https://github.com/microsoft/sarif-sdk/pull/2237)

## **v2.3.16** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/2.3.16) | [Driver](https://www.nuget.org/packages/Sarif.Driver/2.3.16) | [Converters](https://www.nuget.org/packages/Sarif.Converters/2.3.16) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/2.3.16) | [Multitool Library](https://www.nuget.org/packages/Sarif.Multitool.Library/2.3.16)

* BRK: Rename flag `VersionControlInformation` to `VersionControlDetails` from `OptionallyEmittedData`. [#2222](https://github.com/microsoft/sarif-sdk/pull/2222)
* BUG: Fix filtering when using the command `analyze` with custom configuration. [#2230](https://github.com/microsoft/sarif-sdk/pull/2230)
* NEW: If argument `computeFileHashes`, it will be converted to `OptionallyEmittedData.Hashes`. [#2231](https://github.com/microsoft/sarif-sdk/pull/2231)
* NEW: Ensure all command options argument properties are settable (useful for API-driven invocation). [#2234](https://github.com/microsoft/sarif-sdk/pull/2234)
* NEW: TargetUri from context can be relative. [#2235](https://github.com/microsoft/sarif-sdk/pull/2235)

## **v2.3.14** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/2.3.14) | [Driver](https://www.nuget.org/packages/Sarif.Driver/2.3.14) | [Converters](https://www.nuget.org/packages/Sarif.Converters/2.3.14) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/2.3.14) | [Multitool Library](https://www.nuget.org/packages/Sarif.Multitool.Library/2.3.14)

* BUG: Fix concurrency issue in when using `Cache`. [#2215](https://github.com/microsoft/sarif-sdk/pull/2215)
* NEW: `ConsoleLogger` will print exception if that exists. [#2217](https://github.com/microsoft/sarif-sdk/pull/2217)
* BUG: Fix `WebRequest` parameters parse that resulted in regex hang [#2219](https://github.com/microsoft/sarif-sdk/pull/2219)

## **v2.3.11** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/2.3.11) | [Driver](https://www.nuget.org/packages/Sarif.Driver/2.3.11) | [Converters]

* DEPENDENCY BRK: SARIF now requires Newtonsoft.JSON 12.0.3.
* Add `PerRun` splitting strategy for log file refactoring.

## **v2.3.10** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/2.3.10) | [Driver](https://www.nuget.org/packages/Sarif.Driver/2.3.10) | [Converters](https://www.nuget.org/packages/Sarif.Converters/2.3.10) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/2.3.10) | [Multitool Library](https://www.nuget.org/packages/Sarif.Multitool.Library/2.3.10)

* BRK: Rename package `WorkItems` to `Microsoft.WorkItems`. [#2180](https://github.com/microsoft/sarif-sdk/pull/2180)
* BUG: Fix `export-validation-config` exception. [#2181](https://github.com/microsoft/sarif-sdk/pull/2181)

## **v2.3.9** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/2.3.9) | [Driver](https://www.nuget.org/packages/Sarif.Driver/2.3.9) | [Converters](https://www.nuget.org/packages/Sarif.Converters/2.3.9) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/2.3.9) | [Multitool Library](https://www.nuget.org/packages/Sarif.Multitool.Library/2.3.9)

* NEW: Multitool SARIF rewrite accepts `remove` parameter. [#2160](https://github.com/microsoft/sarif-sdk/pull/2160)
* BRK: Remove command `export-validation-docs` and extend `export-validation-rules` command to export markdown file. [#2156](https://github.com/microsoft/sarif-sdk/pull/2156)
* DEPENDENCY BRK: SARIF now requires Newtonsoft.JSON 11.0.2 (rather than 10.0.3). [#2172](https://github.com/microsoft/sarif-sdk/pull/2172)
* BRK: Remove unused `run` argument from FileRegionsCache constructors. [#2173](https://github.com/microsoft/sarif-sdk/pull/2173)
* BRK: Rename various methods in `IFileSystem` and `FileSystem` classes (to consistently prefix all method names with their containing .NET static type, e.g. `Directory`. [#2173](https://github.com/microsoft/sarif-sdk/pull/2173)

## **v2.3.8** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/2.3.8) | [Driver](https://www.nuget.org/packages/Sarif.Driver/2.3.8) | [Converters](https://www.nuget.org/packages/Sarif.Converters/2.3.8) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/2.3.8) | [Multitool Library](https://www.nuget.org/packages/Sarif.Multitool.Library/2.3.8)

* NEW: PACKAGE BRK: Upgrade from .NET Framework 4.5 to .NET Framework 4.5.2. [#2135](https://github.com/microsoft/sarif-sdk/pull/2135)
* NEW: Multitool SARIF merge accepts `threads` parameter. [#2026](https://github.com/microsoft/sarif-sdk/pull/2026)
* NEW: Enable GitHub SourceLink to all project [#2148](https://github.com/microsoft/sarif-sdk/pull/2148)

## **v2.3.7** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/2.3.7) | [Driver](https://www.nuget.org/packages/Sarif.Driver/2.3.7) | [Converters](https://www.nuget.org/packages/Sarif.Converters/2.3.7) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/2.3.7) | [Multitool Library](https://www.nuget.org/packages/Sarif.Multitool.Library/2.3.7)

* DEPENDENCY BRK: SARIF now requires Newtonsoft.JSON 11.0.2 (rather than 10.0.3)
* DEPENDENCY: SARIF TypeScript package now requires minimist 1.2.3 or later (rather than >=1.2.0)
* BUG: Fix index out of range exception when baselining [#2102](https://github.com/microsoft/sarif-sdk/pull/2102)
* NEW: Add a setter to `GitHelper.GitExePath`. [#2110](https://github.com/microsoft/sarif-sdk/pull/2110)
* NEW: `GitHelper` will search in %PATH% variable for `git.exe` instead of its default install location. [#2107](https://github.com/microsoft/sarif-sdk/pull/2107)
* NEW: Add helper in `SarifLog` and `Run` to `ApplyPolicies`. [#2109](https://github.com/microsoft/sarif-sdk/pull/2109)
* NEW: Add a converter for FlawFinder's CSV output format. [#2092](https://github.com/microsoft/sarif-sdk/issues/2092)
* NEW: Multitool SARIF output is now pretty-printed by default. To remove white space, specify `--minify`. [#2098](https://github.com/microsoft/sarif-sdk/issues/2098)
* NEW: The Multitool `query` command can now evaluate properties in the result and rule property bags, for example `sarif query "properties.confidence:f > 0.95 AND rule.properties.category == 'security'"`
* NEW: The validation rule `SARIF1004.ExpressUriBaseIdsCorrectly` now verifies that if an `artifactLocation.uri` is a relative reference, it does not begin with a slash. [#2090](https://github.com/microsoft/sarif-sdk/issues/2090)
* BUG: GitHub policy should not turn off any note level rules. [#2089](https://github.com/microsoft/sarif-sdk/issues/2089)
* NEW: Add `apply-policy` command to Multitool. [#2118](https://github.com/microsoft/sarif-sdk/pull/2118)

## **v2.3.6** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/2.3.6) | [Driver](https://www.nuget.org/packages/Sarif.Driver/2.3.6) | [Converters](https://www.nuget.org/packages/Sarif.Converters/2.3.6) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/2.3.6) | [Multitool Library](https://www.nuget.org/packages/Sarif.Multitool.Library/2.3.6)

* BUG: Restore multitool client app package build.
* BUG: Fix ESLint additional formatter corner cases that result in invalid SARIF.
* NEW: COMMAND-LINE BRK: The analysis rules that validate a SARIF file's compatibility with GitHub Advanced Security code scanning now have rule ids that begin with `GH` rather than `SARIF`.

## **v2.3.5** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/2.3.5) | [Driver](https://www.nuget.org/packages/Sarif.Driver/2.3.5) | [Converters](https://www.nuget.org/packages/Sarif.Converters/2.3.5) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/2.3.5) | [Multitool Library](https://www.nuget.org/packages/Sarif.Multitool.Library/2.3.5)

* NEW: COMMAND-LINE BRK: Validation rule `SARIF2005.ProvideToolProperties` now requires `informationUri`, it allows `dottedQuadFileVersion` to satisfy the requirement that version information be present, and it is configurable.
* NEW: Extract the public APIs from Sarif.Multitool into a new dependency package Sarif.Multitool.Library. Sarif.Multitool remains as a dotnet tool package.
* NEW: Validation rule `SARIF2012.ProvideRuleProperties` now checks for the presence of a friendly name in PascalCase in the `name` property, and is renamed from `ProvideHelpUris` to `ProvideRuleProperties`.
* NEW: The Multitool `rewrite` command now accepts `VersionControlInformation` as an argument to the `--insert` option. This argument populates `run.versionControlProvenance`, and it re-expresses all absolute URIs as relative references with respect to the nearest enclosing repository root, if any.

## **v2.3.4** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/2.3.4) | [Driver](https://www.nuget.org/packages/Sarif.Driver/2.3.4) | [Converters](https://www.nuget.org/packages/Sarif.Converters/2.3.4) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/2.3.4)

* COMMAND-LINE BRK: Change `merge` command output directory argument name to `output-directory`.
* NEW: Add analysis rules appropriate for SARIF files that are to be uploaded to GitHub Advanced Security code scanning.
* BUG: Various Fortify FPR converter improvements (such as improve variable expansion in result messages).
* BUG: The validator no longer reports `SARIF2010.ProvideCodeSnippets` if embedded file content for the specified artifact is present. [#2003](https://github.com/microsoft/sarif-sdk/issues/2003)

## **v2.3.3** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/2.3.3) | [Driver](https://www.nuget.org/packages/Sarif.Driver/2.3.3) | [Converters](https://www.nuget.org/packages/Sarif.Converters/2.3.3) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/2.3.3)

* NEW: Improve `SarifSdkSample` application: use `uriBaseIds`.
* NEW: Add additional checks to SARIF analysis rule `SARIF2004.OptimizeFileSize`.
* NEW: Introduce new SARIF analysis rule `SARIF2016.FileUrisShouldBeRelative`.
* BUG: If you created a URI from an absolute file path (for example, `C:\test\file.c`), then it would be serialized with that exact string, which is not a valid URI. This is now fixed. [#2001](https://github.com/microsoft/sarif-sdk/issues/2001)

## **v2.3.2** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/2.3.2) | [Driver](https://www.nuget.org/packages/Sarif.Driver/2.3.2) | [Converters](https://www.nuget.org/packages/Sarif.Converters/2.3.2) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/2.3.2)

* NEW: The `Sarif.Multitool` command line verbs are now exposed programmatically. For example, the `validate` verb is exposed through the classes `ValidateCommand` and `ValidateOptions`.

## **v2.3.1** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/2.3.1) | [Driver](https://www.nuget.org/packages/Sarif.Driver/2.3.1) | [Converters](https://www.nuget.org/packages/Sarif.Converters/2.3.1) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/2.3.1)

* NEW: Revised and improved validation rules in `Sarif.Multitool`.
* NEW: Properties serialization performance improved (~20% faster load when Results use Properties).
* NEW: Allow result messages to be truncated for display. [#1915](https://github.com/microsoft/sarif-sdk/issues/1915)
* BUG: Rebase URI command now honors `--insert` and `--remove` arguments for injecting or eliding optional data (such as region snippets).
* BUG: Ensure all DateTimes on object model are using DateTimeConverter consistently.
* BUG: Fix DateTime roundtripping in properties collections to follow normal DateTime output format.

## **v2.3.0** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/2.3.0) | [Driver](https://www.nuget.org/packages/Sarif.Driver/2.3.0) | [Converters](https://www.nuget.org/packages/Sarif.Converters/2.3.0) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/2.3.0)

* BUG: `ResultLogJsonWriter` now creates an empty `results` array if there are no results, rather than leaving `results` as `null`. [#1821](https://github.com/microsoft/sarif-sdk/issues/1821)
* BUG: In validation rules, `shortDescription` is now calculated by `GetFirstSentence` method, fixing a bug in sentence breaking. [#1887](https://github.com/microsoft/sarif-sdk/issues/1887)
* BUG: `WorkItemFiler` now logs correctly the details for `LogMetricsForProcessedModel` method [#1896](https://github.com/microsoft/sarif-sdk/issues/1896)
* NEW: Add validation rule `SARIF1019.RuleIdMustBePresentAndConsistent`, which requires every result to have at least one of `result.ruleId` and `result.rule.id`. If both are present, they must be equal. [#1880](https://github.com/microsoft/sarif-sdk/issues/1880)
* NEW: Add validation rule `SARIF1020.ReferToFinalSchema`, which requires that the $schema property should be present, and must refer to the final version of the SARIF 2.1.0 schema. [#1890](https://github.com/microsoft/sarif-sdk/issues/1890)
* NEW: Expose `Run.MergeResultsFrom(Run)` to merge Results from multiple Runs using code from result matching algorithm.
* BRK: Rename `RemapIndicesVisitor` to `RunMergingVisitor` and redesign to control how much merging occurs internally.

## **v2.2.5** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/2.2.5) | [Driver](https://www.nuget.org/packages/Sarif.Driver/2.2.5) | [Converters](https://www.nuget.org/packages/Sarif.Converters/2.2.5) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/2.2.5)

* BUG: Fix SDK doubling Uris with certain escaped characters (ex: '-' and '_') on every Load/Save cycle (cause: <https://github.com/dotnet/runtime/issues/36288>)

## **v2.2.4** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/2.2.4) | [Driver](https://www.nuget.org/packages/Sarif.Driver/2.2.4) | [Converters](https://www.nuget.org/packages/Sarif.Converters/2.2.4) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/2.2.4)

* BUG: Validation rule `SARIF1018.InvalidUriInOriginalUriBaseIds` was not checking for a trailing slash on `uri` properties in `originalUriBaseIds` if `uriBaseId` was present.
* BUG: Build Sarif.Multitool NPM package non-trimmed to avoid more assembly load problems.
* NEW: DeferredList will cache last item returned and won't throw if same instance written. (SarifRewritingVisitor + Deferred OM usable)

## **v2.2.3** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/2.2.3) | [Driver](https://www.nuget.org/packages/Sarif.Driver/2.2.3) | [Converters](https://www.nuget.org/packages/Sarif.Converters/2.2.3) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/2.2.3)

* NEW: Introduce `SarifConstants.SarifFileExtension` with value `".sarif"`.
* NEW: In validation rule `SARIF1018.InvalidUriInOriginalUriBaseIds`, require `uri` values in `originalUriBaseIds` to end with a slash, per the SARIF spec.
* BUG: Result.GetRule will look up by RuleId if RuleIndex not present.
* BUG: Baselining will properly persist Run.Tool.Driver.Rules if Results reference by RuleId.
* BUG: DeferredOM will properly load files with a BOM. (LineMappingStreamReader fix)
* BUG: Remove CsvHelper dependency to avoid assembly load problem in Sarif.Multitool NPM package.

## **v2.2.2** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/2.2.2) | [Driver](https://www.nuget.org/packages/Sarif.Driver/2.2.2) | [Converters](https://www.nuget.org/packages/Sarif.Converters/2.2.2) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/2.2.2)

* BUG: `dotnet tool install` command for Multitool now produces a working installation rather than reporting missing `Sarif.Converters` binary.
* BUG: Result.GetRule will look up by RuleId if RuleIndex not present.
* BUG: Baselining will properly persist Run.Tool.Driver.Rules if Results reference by RuleId.
* BUG: DeferredOM will properly load files with a BOM. (LineMappingStreamReader fix)

## **v2.2.1** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/2.2.1) | [Driver](https://www.nuget.org/packages/Sarif.Driver/2.2.1) | [Converters](https://www.nuget.org/packages/Sarif.Converters/2.2.1) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/2.2.1)

* NEW: Multitool `remove` option now supports `Guids` value to remove `Result.Guid`.
* NEW: Significant Baselining algorithm improvements: dynamic `partialFingerprint` trust, location-specific unique what property matching, 'nearby' matching, correct omitted `Region` property handling, correct `ReportingDescriptor.DeprecatedIds` handling.
* DEPENDENCY BRK: SARIF now requires Newtonsoft.JSON 10.0.3 (rather than 9.0.x).

## **v2.2.0** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/2.2.0) | [Driver](https://www.nuget.org/packages/Sarif.Driver/2.2.0) | [Converters](https://www.nuget.org/packages/Sarif.Converters/2.2.0) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/2.2.0)

* PACKAGE BRK: Update tool directory to netstandard2.1, to reflect use of that version of .NET Core.
* NEW: Multitool `rewrite` command performance when populating regions and snippets is greatly improved.
* NEW: Multitool `insert` option now supports `Guids` value to populate `Result.Guid`.
* API + SCHEMA BRK: Fix typo in schema: suppression.state should be suppression.status according to the spec. [#1785](https://github.com/microsoft/sarif-sdk/issues/1785)
* BUG: Multitool `rewrite` no longer throws when it encounters an invalid value (such as -1) for a region property.
* BUG: ESLint SARIF formatter no longer produces invalid SARIF when given an ESLint message with no rule id. It is treated as a `toolConfigurationNotification`. [#1791](https://github.com/microsoft/sarif-sdk/issues/1791)
* BUG: Resolve crash on converting PREfast log files with non-null but empty help URLs.

## **v2.1.25** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/2.1.25) | [Driver](https://www.nuget.org/packages/Sarif.Driver/2.1.25) | [Converters](https://www.nuget.org/packages/Sarif.Converters/2.1.25) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/2.1.25)

* NEW: The baseliner (available through the Multitool's `match-results-forward` command) now populates `result.provenance.firstDetectionTimeUtc` so you can now track the age of each issue. [#1737](https://github.com/microsoft/sarif-sdk/issues/1737)

## **v2.1.24** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/2.1.24) | [Driver](https://www.nuget.org/packages/Sarif.Driver/2.1.24) | [Converters](https://www.nuget.org/packages/Sarif.Converters/2.1.24) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/2.1.24)

* NEW: Introduce API to partition log files by arbitrary criteria (method `SarifPartitioner.Partition` and class `PartitioningVisitor`).
* BUG: `Tool.CreateFromAssembly` now properly handles file versions that contain extra characters after the "dotted quad" string. [#1728](https://github.com/microsoft/sarif-sdk/issues/1728)

## **v2.1.23** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/2.1.23) | [Driver](https://www.nuget.org/packages/Sarif.Driver/2.1.23) | [Converters](https://www.nuget.org/packages/Sarif.Converters/2.1.23) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/2.1.23)

* API BRK: Remove 'Errors.LogExceptionLoadingPdb' helper (as not relevant to core SDK).
* NEW: Allow emitting non-failure tool notifications as debug/informational messages.
* NEW: `SarifLogger` now populates `tool.driver`'s `organization` and `product` properties instead of adding `"Company"` and `"ProductName"` to `tool.driver'`s property bag. [#1716](https://github.com/microsoft/sarif-sdk/issues/1716)
* NEW: Add `closeWriterOnDispose` argument (with a default of 'true') that indicates whether SarifLogger writers are closed during its Dispose() method. Providing a value of `false` to this argument allows SarifLogger to work against a stream that can subsequently be reused (for example, to deserialize the logged content back to a `SarifLog` instance).
* NEW: Update PREfast converter to render optional suppression data.
* BUG: Update PREfast converter to handle paths with no trailing slash.
* BUG: Baselining now matches the first and last Result per URI as an additional pass.

## **v2.1.22** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/2.1.22) | [Driver](https://www.nuget.org/packages/Sarif.Driver/2.1.22) | [Converters](https://www.nuget.org/packages/Sarif.Converters/2.1.22) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/2.1.22)

* BUG: Fix bug in validation rule `EndTimeMustNotBeBeforeStartTime`, which threw if `invocation.startTimeUtc` was present but `endTimeUtc` was absent.

## **v2.1.21** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/2.1.21) | [Driver](https://www.nuget.org/packages/Sarif.Driver/2.1.21) | [Converters](https://www.nuget.org/packages/Sarif.Converters/2.1.21) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/2.1.21)

* NEW: Provide an API `SarifPartitioner.Filter` that selects results according to a predicate, and filters `run.artifacts` to only those artifacts used by the included results.

## **v2.1.20** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/2.1.20) | [Driver](https://www.nuget.org/packages/Sarif.Driver/2.1.20) | [Converters](https://www.nuget.org/packages/Sarif.Converters/2.1.20) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/2.1.20)

* NEW: Added Stream-based SarifLog.Load and Save overloads
* NEW: Enhanced property bag serialization unit testing. [#1673](https://github.com/microsoft/sarif-sdk/issues/1673)
* BUG: Fix packaging warning NU5048 during build. [#1687](https://github.com/microsoft/sarif-sdk/issues/1687)
* BUG: SarifLogger.Optimized could not be set from the command line. [#1695](https://github.com/microsoft/sarif-sdk/issues/1695)
* BUG: Result Matching now omits previously Absent results.
* BUG: Result Matching properly compares results from the same RuleID when multiple Rules match the same source line.
* BUG: Result Matching works when a result moves and has the line number in the message.
* BUG: Result Matching always assigns Result.CorrelationGuid and Result.Guid.
* BUG: Null hardening in Result Matching
* BUG: Console logger now outputs file location, if available, when writing notifications.

## **v2.1.19** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/2.1.19) | [Driver](https://www.nuget.org/packages/Sarif.Driver/2.1.19) | [Converters](https://www.nuget.org/packages/Sarif.Converters/2.1.19) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/2.1.19)

* Sort driver skimmers by rule id + name during analysis, in order to improve deterministic ordering of log file data.
* API BRK: Convert various public SARIF Driver framework API to prefer abstract ISet<string> type over HashSet<string>.
* API BRK: Remove helper method `SarifUtilities.DeserializeObject` introduced in 2.1.15 to fix. [#1577](https://github.com/microsoft/sarif-sdk/issues/1577)
Now that an underlying bug in `PropertyBagConverter` has been fixed, there is no need to work around it with this helper method. `JsonConvert.DeserializeObject` works fine.
* NEW: Expanding Sarif SDK query mode to support Result.Uri, string StartsWith/EndsWith/Contains.
* NEW: Adding Result.Run and a populating method, so that methods which need the Run context for a given Result have an integrated way to retrieve it.

## **v2.1.17** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/2.1.17) | [Driver](https://www.nuget.org/packages/Sarif.Driver/2.1.17) | [Converters](https://www.nuget.org/packages/Sarif.Converters/2.1.17) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/2.1.17)

* API NON-BRK: emit all core object model members as 'virtual'.
* NEW: Introduce SarifConsolidator to shrink large log files. [#1675](https://github.com/microsoft/sarif-sdk/issues/1675)
* BUG: Analysis rule `SARIF1017.InvalidIndex` incorrectly rejected index-valued properties that referred to taxonomies. [#1678](https://github.com/microsoft/sarif-sdk/issues/1678)
* BUG: `match-results-forward-command` dropped log contents and mishandled `rules` array. [#1684](https://github.com/microsoft/sarif-sdk/issues/1684)

## **v2.1.16** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/2.1.16) | [Driver](https://www.nuget.org/packages/Sarif.Driver/2.1.16) | [Converters](https://www.nuget.org/packages/Sarif.Converters/2.1.16) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/2.1.16)

* BUGFIX, BRK: In the Multitool `page` command, the default for `--force` was `true` and it could not be changed. [#1630](https://github.com/microsoft/sarif-sdk/issues/1630)
* BUG: The Multitool `match-results-forward` command failed if results included logical locations. [#1656](https://github.com/microsoft/sarif-sdk/issues/1656)
* BUG: `SarifLogger(ReportingDescriptor rule, Result result)` failed if it tried to log a result whose `ruleId` was a sub-rule; for example, `rule.Id == "TEST0001"` but `result.ruleId == "TEST0001/1"`. [#1668](https://github.com/microsoft/sarif-sdk/issues/1668)
* NEW: Implement results and notifications caching when `--hashes` is specified on the SARIF driver command line.

## **v2.1.15** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/2.1.15) | [Driver](https://www.nuget.org/packages/Sarif.Driver/2.1.15) | [Converters](https://www.nuget.org/packages/Sarif.Converters/2.1.15) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/2.1.15)

* BUG: Validation rule `SARIF1015.UriMustBeAbsolute` incorrectly required `originalUriBaseIds` to be contain URIs. [#1485](https://github.com/microsoft/sarif-sdk/issues/1485)
* BUG: Persist Fortify rule metadata properties. [#1490](https://github.com/microsoft/sarif-sdk/issues/1490)
* BUG: Multitool transform mishandled dottedQuadFileVersion. [#1532](https://github.com/microsoft/sarif-sdk/issues/1532)
* BUG: Restore missing FxCop converter unit test. [#1575](https://github.com/microsoft/sarif-sdk/issues/1575)
* BUG: Multitool transform mishandled date/time values in property bags. [#1577](https://github.com/microsoft/sarif-sdk/issues/1577)
* BUG: Multitool transform could not upgrade SARIF files from the sarif-2.1.0-rtm.1 schema. [#1584](https://github.com/microsoft/sarif-sdk/issues/1584)
* BUG: Multitool merge command produced invalid SARIF if there were 0 input files. [#1592](https://github.com/microsoft/sarif-sdk/issues/1592)
* BUG: FortifyFpr converter produced invalid SARIF. [#1593](https://github.com/microsoft/sarif-sdk/issues/1593)
* BUG: FxCop converter produced empty `result.message` objects. [#1594](https://github.com/microsoft/sarif-sdk/issues/1594)
* BUG: Some Multitool commands required --force even if --inline was specified. [#1642](https://github.com/microsoft/sarif-sdk/issues/1642)
* NEW: Add validation rule to ensure correctness of `originalUriBaseIds` entries. [#1485](https://github.com/microsoft/sarif-sdk/issues/1485)
* NEW: Improve presentation of option validation messages from the Multitool `page` command. [#1629](https://github.com/microsoft/sarif-sdk/issues/1629)

## **v2.1.14** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/2.1.14) | [Driver](https://www.nuget.org/packages/Sarif.Driver/2.1.14) | [Converters](https://www.nuget.org/packages/Sarif.Converters/2.1.14) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/2.1.14)

* BUG: FxCop converter produced logicalLocation.index but did not produce the run.logicalLocations array. [#1571](https://github.com/microsoft/sarif-sdk/issues/1571)
* BUG: Include Sarif.WorkItemFiling.dll in the Sarif.Multitool NuGet package. [#1636](https://github.com/microsoft/sarif-sdk/issues/1636)
* NEW: Add validation rule to ensure that all array-index-valued properties are consistent with their respective arrays.

## **v2.1.13** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/2.1.13) | [Driver](https://www.nuget.org/packages/Sarif.Driver/2.1.13) | [Converters](https://www.nuget.org/packages/Sarif.Converters/2.1.13) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/2.1.13)

* BUG: Respect the --force option in Sarif.Multitool rather than overwriting the output file. [#1340](https://github.com/microsoft/sarif-sdk/issues/1340)
* BUG: Accept URI-valued properties whose value is the empty string. [#1632](https://github.com/microsoft/sarif-sdk/issues/1632)

## **v2.1.12** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/2.1.12) | [Driver](https://www.nuget.org/packages/Sarif.Driver/2.1.12) | [Converters](https://www.nuget.org/packages/Sarif.Converters/2.1.12) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/2.1.12)

* BUG: Improve handling of `null` values in property bags. [#1581](https://github.com/microsoft/sarif-sdk/issues/1581)

## **v2.1.11** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/2.1.11) | [Driver](https://www.nuget.org/packages/Sarif.Driver/2.1.11) | [Converters](https://www.nuget.org/packages/Sarif.Converters/2.1.11) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/2.1.11)

* BUG: Result matching should prefer the suppression info from the current run. [#1600](https://github.com/microsoft/sarif-sdk/issues/1600)

## **v2.1.10** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/2.1.10) | [Driver](https://www.nuget.org/packages/Sarif.Driver/2.1.10) | [Converters](https://www.nuget.org/packages/Sarif.Converters/2.1.10) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/2.1.10)

* BUG: Resolve a performance issue in web request parsing code. <https://github.com/microsoft/sarif-sdk/issues/1608>

## **v2.1.9** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/2.1.9) | [Driver](https://www.nuget.org/packages/Sarif.Driver/2.1.9) | [Converters](https://www.nuget.org/packages/Sarif.Converters/2.1.9) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/2.1.9)

* NEW: add --remove switch to eliminate certain properties (currently timestamps only) from log file output.
* BUG: remove verbose 'Analyzing file..' reporting for drivers.

## **v2.1.8** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/2.1.8) | [Driver](https://www.nuget.org/packages/Sarif.Driver/2.1.8) | [Converters](https://www.nuget.org/packages/Sarif.Converters/2.1.8) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/2.1.8)

* BUG: Add missing `"additionalProperties": false` constraints to schema; add missing object descriptions and improve other object descriptions in schema; update schema version to -rtm.4.

## **v2.1.7** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/2.1.7) | [Driver](https://www.nuget.org/packages/Sarif.Driver/2.1.7) | [Converters](https://www.nuget.org/packages/Sarif.Converters/2.1.7) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/2.1.7)

* BUG: Multitool rewrite InsertOptionalData operations fail if a result object references `run.artifacts` using the `index` property.
* BUG: The `SarifCurrentToVersionOneVisitor` was not translating v2 `result.partialFingerprints` to v1 `result.toolFingerprintContribution`. [#1556](https://github.com/microsoft/sarif-sdk/issues/1556)
* BUG: The `SarifCurrentToVersionOneVisitor` was dropping `run.id` and emitting an empty `run.stableId`. [#1557](https://github.com/microsoft/sarif-sdk/issues/1557)

## **v2.1.6** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/2.1.6) | [Driver](https://www.nuget.org/packages/Sarif.Driver/2.1.6) | [Converters](https://www.nuget.org/packages/Sarif.Converters/2.1.6) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/2.1.6)

* BUG: Fortify FPR converter does not populate originalUriBaseIds if the source is a drive letter (e.g. C:)
* BUG: Multitool rebaseUri command throws null reference exception if results reference run.artifacts using the index property.
* BUG: Pre-release transformer does not upgrade schema uri if input version is higher than rtm.1.

## **v2.1.5** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/2.1.5) | [Driver](https://www.nuget.org/packages/Sarif.Driver/2.1.5) | [Converters](https://www.nuget.org/packages/Sarif.Converters/2.1.5) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/2.1.5)

* Change schemas back to draft-04 to reenable Intellisense in the Visual Studio JSON editor.

## **v2.1.4** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/2.1.4) | [Driver](https://www.nuget.org/packages/Sarif.Driver/2.1.4) | [Converters](https://www.nuget.org/packages/Sarif.Converters/2.1.4) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/2.1.4)

* BUG: Fix bugs related to parsing the query portion of a URI, and to the parsing of header strings.
* API NON-BRK: Introduce `WebRequest.TryParse` and `WebResponse.TryParse` to accompany existing `Parse` methods.

## **v2.1.3** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/2.1.3) | [Driver](https://www.nuget.org/packages/Sarif.Driver/2.1.3) | [Converters](https://www.nuget.org/packages/Sarif.Converters/2.1.3) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/2.1.3)

* Change schema uri to secure (https) instance.
* BUG: Fix tranformer bug where schema id would not be updated if no other transformation occurred.
* BUG: `ThreadFlowLocation.Kind` value is getting lost during pre-release transformation. [#1502](https://github.com/microsoft/sarif-sdk/issues/1502)
* BUG: `Location.LogicalLocation` convenience setter mishandles null. [#1514](https://github.com/microsoft/sarif-sdk/issues/1514)
* BUG: Upgrade schemas to latest version (remove `draft-04` from `$schema` property and change `id` to `$id`). This is necessary because the schemas use the `uri-reference` format, which was not defined in draft-04. [#1521](https://github.com/microsoft/sarif-sdk/issues/1521)
* API BRK: The `Init` methods in the Autogenerated SARIF object model classes are now `protected virtual`. This enables derived classes to add additional properties without having to copy the entire code of the `Init` method.
* BUG: Transformation from SARIF 1.0 to 2.x throws `ArgumentOutOfRangeException`, if `result.locations` is an empty array. [#1526](https://github.com/microsoft/sarif-sdk/issues/1526)
* BUG: Add `Result.Level` (and remove `Result.Rank`) for Fortify Converter based on MicroFocus feedback.
* BUG: Invocation constructor should set `executionSuccessful` to true by default.
* BUG: Contrast security converter now populates `ThreadFlowLocation.Location`. [#1530](https://github.com/microsoft/sarif-sdk/issues/1530)
* BUG: Contrast Security converter no longer emits incomplete `Artifact` objects. [#1529](https://github.com/microsoft/sarif-sdk/issues/1529)
* BUG: Fix crashing bugs and logic flaws in `ArtifactLocation.TryReconstructAbsoluteUri`.
* NEW: Provide a SARIF converter for Visual Studio log files.
* NEW: Extend the `PrereleaseCompatibilityTransformer` to handle SARIF v1 files.
* API NON-BRK: Introduce `WebRequest.Parse` and `WebResponse.Parse` to parse web traffic strings into SARIF `WebRequest` and `WebResponse` objects.
* API NON-BRK: Introduce `PropertyBagHolder.{Try}GetSerializedPropertyInfo`, a safe way of retrieving a property whose type is unknown.

## **v2.1.2** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/2.1.2) | [Driver](https://www.nuget.org/packages/Sarif.Driver/2.1.2) | [Converters](https://www.nuget.org/packages/Sarif.Converters/2.1.2) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/2.1.2)

* API BRK: Change location.logicalLocation to logicalLocations array. [oasis-tcs/sarif-spec#414](https://github.com/oasis-tcs/sarif-spec/issues/414)

## **v2.1.1** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/2.1.1) | [Driver](https://www.nuget.org/packages/Sarif.Driver/2.1.1) | [Converters](https://www.nuget.org/packages/Sarif.Converters/2.1.1) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/2.1.1)

* BUG: Multitool crashes on launch: Can't find CommandLine.dll. [#1487](https://github.com/microsoft/sarif-sdk/issues/1487)

## **v2.1.0** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/2.1.0) | [Driver](https://www.nuget.org/packages/Sarif.Driver/2.1.0) | [Converters](https://www.nuget.org/packages/Sarif.Converters/2.1.0) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/2.1.0)

* API NON-BRK: `PhysicalLocation.id` property is getting lost during 2.1.0 pre-release transformation. [#1479](https://github.com/microsoft/sarif-sdk/issues/1479)
* Add support for converting TSLint logs to SARIF
* Add support for converting Pylint logs to SARIF

## **v2.1.0-rtm.0** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/2.1.0-rtm.0) | [Driver](https://www.nuget.org/packages/Sarif.Driver/2.1.0-rtm.0) | [Converters](https://www.nuget.org/packages/Sarif.Converters/2.1.0-rtm.0)) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/2.1.0-rtm.0)

* API BRK: OneOf `graphTraversal.runGraphIndex` and `graphTraversal.resultGraphIndex` is required.
* API NON-BRK: Add address.kind well-known values "instruction" and "data". [oasis-tcs/sarif-spec#397](https://github.com/oasis-tcs/sarif-spec/issues/397)
* API BRK: Rename `invocation.toolExecutionSuccessful` to `invocation.executionSuccessful`. [oasis-tcs/sarif-spec#399](https://github.com/oasis-tcs/sarif-spec/issues/399)
* API BRK: Add regex patterns for guid and language in schema.
* API NON-BRK: Add `run.specialLocations` in schema. [oasis-tcs/sarif-spec#396](https://github.com/oasis-tcs/sarif-spec/issues/396)
* API BRK: Improve `address` object design. [oasis-tcs/sarif-spec#401](https://github.com/oasis-tcs/sarif-spec/issues/401)

## **v2.1.0-beta.2** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/2.1.0-beta.2) | [Driver](https://www.nuget.org/packages/Sarif.Driver/2.1.0-beta.2) | [Converters](https://www.nuget.org/packages/Sarif.Converters/2.1.0-beta.2)) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/2.1.0-beta.2)

* API NON-BRK: Change `request.target` type to string. [oasis-tcs/sarif-spec#362](https://github.com/oasis-tcs/sarif-spec/issues/362)
* API BRK: anyOf `physicalLocation.artifactLocation` and `physicalLocation.address` is required. [oasis-tcs/sarif-spec#353](https://github.com/oasis-tcs/sarif-spec/issues/353)
* API BRK: Rename `run.defaultFileEncoding` to `run.defaultEncoding`.
* API NON-BRK: Add `threadFlowLocation.taxa`. [oasis-tcs/sarif-spec#381](https://github.com/oasis-tcs/sarif-spec/issues/381)
* API BRK: anyOf `message.id` and `message.text` is required.
* API NON-BRK: Add `request.noResponseReceived` and `request.failureReason`. [oasis-tcs/sarif-spec#378](https://github.com/oasis-tcs/sarif-spec/issues/378)
* API BRK: anyOf `externalPropertyFileReference.guid` and `externalPropertyFileReference.location` is required.
* API BRK: `artifact.length` should have `default: -1, minimum: -1` values.
* API BRK: Rename `fix.changes` to `fix.artifactChanges`.
* API BRK: Each redaction token in an originalUriBaseId represents a unique location. [oasis-tcs/sarif-spec#377](https://github.com/oasis-tcs/sarif-spec/issues/377)
* API BRK: Rename file related enums in `artifact.roles`.
* API BRK: anyOf `artifactLocation.uri` and `artifactLocation.index` is required.
* API BRK: `multiformatMessageString.text` is required.
* API BRK: `inlineExternalProperties` array must have unique items.
* API BRK: `run.externalPropertyFileReferences`, update unique flag and minItems on every item according to spec.
* API BRK: `run.markdownMessageMimeType` should be removed from schema.
* API BRK: `externalPropertyFileReference.itemCount` should have a minimum value of 1.
* API NON-BRK: Add `toolComponent.informationUri` property.
* API NON-BRK: `toolComponent.isComprehensive` default value should be false.
* API BRK: `artifact.offset` minimum value allowed should be 0.
* API NON-BRK: Add `directory` enum value in `artifact.roles`.
* API BRK: `result.suppressions` array items should be unique and default to null.
* API NON-BRK: Add `suppression.guid` in schema.
* API BRK: `graph.id` should be removed from schema.
* API BRK: `edgeTraversal.stepOverEdgeCount` minimum should be 0.
* API BRK: `threadFlowLocation.nestingLevel` minimum should be 0.
* API BRK: `threadFlowLocation.importance` should default to `important`.
* API BRK: `request.index` should have default: -1, minimum: -1.
* API BRK: `response.index` should have default: -1, minimum: -1.
* API NON-BRK: `externalProperties.version` is not a required property if it is not root element.
* API NON-BRK: Add artifact roles for configuration files. [oasis-tcs/sarif-spec#372](https://github.com/oasis-tcs/sarif-spec/issues/372)
* API NON-BRK: Add suppression.justification. [oasis-tcs/sarif-spec#373](https://github.com/oasis-tcs/sarif-spec/issues/373)
* API NON-BRK: Associate descriptor metadata with thread flow locations. [oasis-tcs/sarif-spec#381](https://github.com/oasis-tcs/sarif-spec/issues/381)
* API BRK: Move `location.physicalLocation.id` to `location.id`. [oasis-tcs/sarif-spec#375](https://github.com/oasis-tcs/sarif-spec/issues/375)
* API BRK: `result.stacks` array should have unique items.
* API BRK: `result.relatedLocations` array should have unique items.
* API BRK: Separate `suppression` `status` from `kind`. [oasis-tcs/sarif-spec#371](https://github.com/oasis-tcs/sarif-spec/issues/371)
* API BRK: `reportingDescriptorReference` requires anyOf (`index`, `guid`, `id`).
* API BRK: Rename `request` object and related properties to `webRequest`.
* API BRK: Rename `response` object and related properties to `webResponse`.
* API NON-BRK: Add `locationRelationship` object. [oasis-tcs/sarif-spec#375](https://github.com/oasis-tcs/sarif-spec/issues/375)
* API BRK: `externalPropertyFileReference.itemCount` can be 0 and defaults to minimum: -1, default: -1.
* API BRK: `threadFlowLocation.executionOrder` can be 0 and defaults to -1, so minimum: -1, default: -1
* API BRK: Rename artifact role `traceFile` to `tracedFile`.
* API NON-BRK: Add artifact role `debugOutputFile`.
* API NON-BRK: Add `value` to `threadFlowLocation.kinds`.
* API NON-BRK: Add a new value to `result.kind`: `informational`.
* API NON-BRK: add `address.kind`values `function` and `page`.
* API NON-BRK: `run.columnKind` has no default value.
* API NON-BRK: In the `reportingDescriptorRelationship` object, add a property `description` of type `message`, optional.
* API NON-BRK: In the `locationRelationship` object, add a property `description` of type `message`, optional.
* API BRK: `region.byteOffset` should have default: -1, minimum: -1.
* API BRK: Change `notification.physicalLocation` of type `physicalLocation` to `notification.locations` of type `locations`.

## **v2.1.0-beta.1** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/2.1.0-beta.1) | [Driver](https://www.nuget.org/packages/Sarif.Driver/2.1.0-beta.1) | [Converters](https://www.nuget.org/packages/Sarif.Converters/2.1.0-beta.1)) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/2.1.0-beta.1))

* API BRK: Change `request.uri` to `request.target`. [oasis-tcs/sarif-spec#362](https://github.com/oasis-tcs/sarif-spec/issues/362)

## **v2.1.0-beta.0** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/2.1.0-beta.0) | [Driver](https://www.nuget.org/packages/Sarif.Driver/2.1.0-beta.0) | [Converters](https://www.nuget.org/packages/Sarif.Converters/2.1.0-beta.0)) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/2.1.0-beta.0))

* API BRK: All SARIF state dictionaries now contains multiformat strings as values. [oasis-tcs/sarif-spec#361](https://github.com/oasis-tcs/sarif-spec/issues/361)
* API NON-BRK: Define `request` and `response` objects. [oasis-tcs/sarif-spec#362](https://github.com/oasis-tcs/sarif-spec/issues/362)

## **v2.0.0-csd.2.beta.2019.04-03.3** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/2.0.0-csd.2.beta.2019.04-03.3) | [Driver](https://www.nuget.org/packages/Sarif.Driver/2.0.0-csd.2.beta.2019.04-03.3) | [Converters](https://www.nuget.org/packages/Sarif.Converters/2.0.0-csd.2.beta.2019.04-03.3)) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/2.0.0-csd.2.beta.2019.04-03.3))

* API BRK: Rename `reportingDescriptor.descriptor` to `reportingDescriptor.target`. [oasis-tcs/sarif-spec#356](https://github.com/oasis-tcs/sarif-spec/issues/356)
* API NON-BRK: Remove `canPrecedeOrFollow` from relationship kind list. [oasis-tcs/sarif-spec#356](https://github.com/oasis-tcs/sarif-spec/issues/356)

## **v2.0.0-csd.2.beta.2019.04-03.2** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/2.0.0-csd.2.beta.2019.04-03.2) | [Driver](https://www.nuget.org/packages/Sarif.Driver/2.0.0-csd.2.beta.2019.04-03.2) | [Converters](https://www.nuget.org/packages/Sarif.Converters/2.0.0-csd.2.beta.2019.04-03.2)) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/2.0.0-csd.2.beta.2019.04-03.2))

* API NON-BRK: Add `module` to `address.kind`. [oasis-tcs/sarif-spec#353](https://github.com/oasis-tcs/sarif-spec/issues/353)
* API BRK: `address.baseAddress` & `address.offset` to int. [oasis-tcs/sarif-spec#353](https://github.com/oasis-tcs/sarif-spec/issues/353)
* API BRK: Update how reporting descriptors describe their taxonomic relationships. [oasis-tcs/sarif-spec#356](https://github.com/oasis-tcs/sarif-spec/issues/356)
* API NON-BRK: Add `initialState` and `immutableState` properties to thread flow object. Add `immutableState` to `graphTraversal` object. [oasis-tcs/sarif-spec#168](https://github.com/oasis-tcs/sarif-spec/issues/168)

## **v2.0.0-csd.2.beta.2019.04-03.1** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/2.0.0-csd.2.beta.2019.04-03.1) | [Driver](https://www.nuget.org/packages/Sarif.Driver/2.0.0-csd.2.beta.2019.04-03.1) | [Converters](https://www.nuget.org/packages/Sarif.Converters/2.0.0-csd.2.beta.2019.04-03.1)) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/2.0.0-csd.2.beta.2019.04-03.1))

* API BRK: Rename `message.messageId` property to `message.id`. <https://github.com/oasis-tcs/sarif-spec/issues/352>

## **v2.0.0-csd.2.beta.2019.04-03.0** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/2.0.0-csd.2.beta.2019.04-03.0) | [Driver](https://www.nuget.org/packages/Sarif.Driver/2.0.0-csd.2.beta.2019.04-03.0) | [Converters](https://www.nuget.org/packages/Sarif.Converters/2.0.0-csd.2.beta.2019.04-03.0)) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/2.0.0-csd.2.beta.2019.04-03.0))

* API NON-BRK: Introduce new localization mechanism (post ballot changes). [oasis-tcs/sarif-spec#338](https://github.com/oasis-tcs/sarif-spec/issues/338)
* API BRK: Add `address` property to a `location` object (post ballot changes). [oasis-tcs/sarif-spec#302](https://github.com/oasis-tcs/sarif-spec/issues/302)
* API NON-BRK: Define result `taxonomies`. [oasis-tcs/sarif-spec#314](https://github.com/oasis-tcs/sarif-spec/issues/314)
* API NON-BRK: Define a `reportingDescriptorReference` object. [oasis-tcs/sarif-spec#324](https://github.com/oasis-tcs/sarif-spec/issues/324)
* API BRK: Change `run.graphs` and `result.graphs` from objects to arrays. [oasis-tcs/sarif-spec#326](https://github.com/oasis-tcs/sarif-spec/issues/326)
* API BRK: External property file related renames (post ballot changes). [oasis-tcs/sarif-spec#335](https://github.com/oasis-tcs/sarif-spec/issues/335)
* API NON-BRK: Allow toolComponents to be externalized. [oasis-tcs/sarif-spec#337](https://github.com/oasis-tcs/sarif-spec/issues/337)
* API BRK: Rename all `instanceGuid` properties to `guid`. [oasis-tcs/sarif-spec#341](https://github.com/oasis-tcs/sarif-spec/issues/341)
* API NON-BRK: Add `reportingDescriptor.deprecatedNames` and `deprecatedGuids` to match `deprecatedIds` property. [oasis-tcs/sarif-spec#346](https://github.com/oasis-tcs/sarif-spec/issues/346)
* API NON-BRK: Add `referencedOnCommandLine` as a role. [oasis-tcs/sarif-spec#347](https://github.com/oasis-tcs/sarif-spec/issues/347)
* API NON-BRK: Rename `reportingConfigurationOverride` to `configurationOverride`. [oasis-tcs/sarif-spec#350](https://github.com/oasis-tcs/sarif-spec/issues/350)

## **v2.0.0-csd.2.beta.2019.02-20** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/2.0.0-csd.2.beta.2019.02-20) | [Driver](https://www.nuget.org/packages/Sarif.Driver/2.0.0-csd.2.beta.2019.02-20) | [Converters](https://www.nuget.org/packages/Sarif.Converters/2.0.0-csd.2.beta.2019.02-20)) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/2.0.0-csd.2.beta.2019.02-20))

* COMMAND-LINE BRK: Rename `--sarif-version` to `--sarif-output-version`. Remove duplicative tranform `--target-version` command-line argument.
* COMMAND-LINE NON-BRK: add `--inline` option to multitool `rebaseuri` verb, to write output directly into input files.
* API NON-BRK: Add additional properties to `toolComponent`. [oasis-tcs/sarif-spec#336](https://github.com/oasis-tcs/sarif-spec/issues/336)
* API NON-BRK: Provide a caching mechanism for duplicated code flow data. [oasis-tcs/sarif-spec#320](https://github.com/oasis-tcs/sarif-spec/issues/320)
* API NON-BRK: Add `inlineExternalPropertyFiles` at the log level. [oasis-tcs/sarif-spec#321](https://github.com/oasis-tcs/sarif-spec/issues/321)
* API NON-BRK: Update logical location kinds to accommodate XML and JSON paths. [oasis-tcs/sarif-spec#291](https://github.com/oasis-tcs/sarif-spec/issues/291)
* API NON-BRK: Define result taxonomies. [oasis-tcs/sarif-spec#314](https://github.com/oasis-tcs/sarif-spec/issues/314)
* API BRK: Remove `invocation.attachments`, now replaced by `run.tool.extensions`. [oasis-tcs/sarif-spec#327](https://github.com/oasis-tcs/sarif-spec/issues/327)
* API NON-BRK: Introduce new localization mechanism. [oasis-tcs/sarif-spec#338](https://github.com/oasis-tcs/sarif-spec/issues/338)
* API BRK: Remove `tool.language` and localization support. [oasis-tcs/sarif-spec#325](https://github.com/oasis-tcs/sarif-spec/issues/325)
* API NON-BRK: Add additional properties to toolComponent. [oasis-tcs/sarif-spec#336](https://github.com/oasis-tcs/sarif-spec/issues/336)
* API BRK: Rename `invocation.toolNotifications` and `invocation.configurationNotifications` to `toolExecutionNotifications` and `toolConfigurationNotifications`. [oasis-tcs/sarif-spec#330](https://github.com/oasis-tcs/sarif-spec/issues/330)
* API BRK: Add address property to a location object (and other nodes). [oasis-tcs/sarif-spec#302](https://github.com/oasis-tcs/sarif-spec/issues/302)
* API BRK: External property file related renames. [oasis-tcs/sarif-spec#335](https://github.com/oasis-tcs/sarif-spec/issues/335)

## **v2.0.0-csd.2.beta.2019.01-24.1** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/2.0.0-csd.2.beta.2019.01-24.1) | [Driver](https://www.nuget.org/packages/Sarif.Driver/2.0.0-csd.2.beta.2019.01-24.1) | [Converters](https://www.nuget.org/packages/Sarif.Converters/2.0.0-csd.2.beta.2019.01-24.1)) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/2.0.0-csd.2.beta.2019.01-24.1))

* BUG: `region.charOffset` default value should be -1 (invalid value) rather than 0. Fixes an issue where `region.charLength` is > 0 but `region.charOffset` is absent (because its value of 0 was incorrectly elided due to being the default value).

## **v2.0.0-csd.2.beta.2019.01-24** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/2.0.0-csd.2.beta.2019.01-24) | [Driver](https://www.nuget.org/packages/Sarif.Driver/2.0.0-csd.2.beta.2019.01-24) | [Converters](https://www.nuget.org/packages/Sarif.Converters/2.0.0-csd.2.beta.2019.01-24)) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/2.0.0-csd.2.beta.2019.01-24))

* BUG: SDK compatibility update for sample apps.
* BUG: Add Sarif.Multitool.exe.config file to multitool package to resolve "Could not load file or assembly `Newtonsoft.Json, Version=9.0.0.0`" exception on using validate command.
* API BRK: rename baselineState `existing` value to `unchanged`. Add new baselineState value `updated`. [oasis-tcs/sarif-spec#312](https://github.com/oasis-tcs/sarif-spec/issues/312)
* API BRK: unify result and notification failure levels (`note`, `warning`, `error`). Break out result evaluation state into `result.kind` property with values `pass`, `fail`, `open`, `review`, `notApplicable`. [oasis-tcs/sarif-spec#317](https://github.com/oasis-tcs/sarif-spec/issues/317)
* API BRK: remove IRule entirely, in favor of utilizing ReportingDescriptor base class.
* API BRK: define `toolComponent` object to persist tool data. The `tool.driver` component documents the standard driver metadata. `tool.extensions` is an array of `toolComponent` instances that describe extensions to the core analyzer. This change also deletes `tool.sarifLoggerVersion` (from the newly created `toolComponent` object) due to its lack of utility. Adds `result.extensionIndex` to allow results to be associated with a plug-in. `toolComponent` also added as a new file role. [oasis-tcs/sarif-spec#179](https://github.com/oasis-tcs/sarif-spec/issues/179)
* API BRK: Remove `run.resources` object. Rename `rule` object to `reportingDescriptor`. Move rule and notification reportingDescriptor objects to `tool.notificationDescriptors` and `tool.ruleDescriptors`. `resources.messageStrings` now located at `toolComponent.globalMessageStrings`. `rule.configuration` property now named `reportingDescriptor.defaultConfiguration`. `reportingConfiguration.defaultLevel` and `reportingConfiguration.defaultRank` simplified to `reportingConfiguration.level` and `reportingConfiguration.rank`. Actual runtime reportingConfiguration persisted to new array of reportingConfiguration objects at `invocation.reportingConfiguration`. [oasis-tcs/sarif-spec#311](https://github.com/oasis-tcs/sarif-spec/issues/311)
* API BRK: `run.richTextMessageMimeType` renamed to `run.markdownMessageMimeType`. `message.richText` renamed to `message.markdown`. `message.richMessageId` deleted. Create `multiformatMessageString` object, that holds plain text and markdown message format strings. `reportingDescriptor.messageStrings` is now a dictionary of these objects, keyed by message id. `reporting.Descriptor.richMessageStrings` dictionary is deleted. [oasis-tcs/sarif-spec#319](https://github.com/oasis-tcs/sarif-spec/issues/319)
* API BRK: `threadflowLocation.kind` is now `threadflowLocation.kinds`, an array of strings that categorize the thread flow location. [oasis-tcs/sarif-spec#202](https://github.com/oasis-tcs/sarif-spec/issues/202)
* API BRK: `file` renamed to `artifact`. `fileLocation` renamed to `artifactLocation`. `run.files` renamed to `run.artifacts`. [oasis-tcs/sarif-spec#309](https://github.com/oasis-tcs/sarif-spec/issues/309)

## **v2.0.0-csd.2.beta.2019-01-09** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/2.0.0-csd.2.beta.2019-01-09) | [Driver](https://www.nuget.org/packages/Sarif.Driver/2.0.0-csd.2.beta.2019-01-09) | [Converters](https://www.nuget.org/packages/Sarif.Converters/2.0.0-csd.2.beta.2019-01-09) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/2.0.0-csd.2.beta.2019-01-09)

* BUG: Result matching improvements in properties persistence.
* NEW: Fortify FPR converter improvements.
* API NON-BRK: Remove uniqueness requirement from `result.locations`.
* API NON-BRK: Add `run.newlineSequences` to schema. [oasis-tcs/sarif-spec#169](https://github.com/oasis-tcs/sarif-spec/issues/169)
* API NON-BRK: Add `rule.deprecatedIds` to schema. [oasis-tcs/sarif-spec#293](https://github.com/oasis-tcs/sarif-spec/issues/293)
* API NON-BRK: Add `versionControlDetails.mappedTo`. [oasis-tcs/sarif-spec#248](https://github.com/oasis-tcs/sarif-spec/issues/248)
* API NON-BRK: Add result.rank`. Add`ruleConfiguration.defaultRank`.
* API NON-BRK: Add `file.sourceLocation` and `region.sourceLanguage` to guide in snippet colorization. `run.defaultSourceLanguage` provides a default value. [oasis-tcs/sarif-spec#286](https://github.com/oasis-tcs/sarif-spec/issues/286)
* API NON-BRK: default values for `result.rank` and `ruleConfiguration.defaultRank` is now -1.0 (from 0.0). [oasis-tcs/sarif-spec#303](https://github.com/oasis-tcs/sarif-spec/issues/303)
* API BRK: Remove `run.architecture` [oasis-tcs/sarif-spec#262](https://github.com/oasis-tcs/sarif-spec/issues/262)
* API BRK: `result.message` is now a required property [oasis-tcs/sarif-spec#283](https://github.com/oasis-tcs/sarif-spec/issues/283)
* API BRK: Rename `tool.fileVersion` to `tool.dottedQuadFileVersion` [oasis-tcs/sarif-spec#274](https://github.com/oasis-tcs/sarif-spec/issues/274)
* API BRK: Remove `open` from valid rule default configuration levels. The transformer remaps this value to `note`. [oasis-tcs/sarif-spec#288](https://github.com/oasis-tcs/sarif-spec/issues/288)
* API BRK: `run.columnKind` default value is now `unicodeCodePoints`. The transformer will inject `utf16CodeUnits`, however, when this property is absent, as this value is a more appropriate default for the Windows platform. [#1160](https://github.com/Microsoft/sarif-sdk/pull/1160)
* API BRK: Make `run.logicalLocations` an array, not a dictionary. Add result.logicalLocationIndex to point to associated logical location.
* API BRK: `run.externalFiles` renamed to `run.externalPropertyFiles`, which is not a bundle of external property file objects. NOTE: no transformation will be provided for legacy versions of the external property files API.
* API BRK: rework `result.provenance` object, including moving result.conversionProvenance to `result.provenance.conversionSources`. NOTE: no transformation currently exists for this update.
* API BRK: Make `run.files` an array, not a dictionary. Add fileLocation.fileIndex to point to a file object associated with the location within `run.files`.
* API BRK: Make `resources.rules` an array, not a dictionary. Add result.ruleIndex to point to a rule object associated with the result within `resources.rules`.
* API BRK: `run.logicalLocations` now requires unique array elements. [oasis-tcs/sarif-spec#304](https://github.com/oasis-tcs/sarif-spec/issues/304)

## **v2.0.0-csd.2.beta.2018-10-10.2** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/2.0.0-csd.2.beta.2018-10-10.2) | [Driver](https://www.nuget.org/packages/Sarif.Driver/2.0.0-csd.2.beta.2018-10-10.2) | [Converters](https://www.nuget.org/packages/Sarif.Converters/2.0.0-csd.2.beta.2018-10-10.2) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/2.0.0-csd.2.beta.2018-10-10.2)

* BUG: Don`t emit v2 analysisTarget if there is no v1 resultFile.
* BUILD: Bring NuGet publishing scripts into conformance with new Microsoft requirements.

## **v2.0.0-csd.2.beta.2018-10-10.1** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/2.0.0-csd.2.beta.2018-10-10.1) | [Driver](https://www.nuget.org/packages/Sarif.Driver/2.0.0-csd.2.beta.2018-10-10.1) | [Converters](https://www.nuget.org/packages/Sarif.Converters/2.0.0-csd.2.beta.2018-10-10.1) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/2.0.0-csd.2.beta.2018-10-10.1)

* BUG: Persist region information associated with analysis target

## **v2.0.0-csd.2.beta.2018-10-10** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/2.0.0-csd.2.beta.2018-10-10) | [Driver](https://www.nuget.org/packages/Sarif.Driver/2.0.0-csd.2.beta.2018-10-10) | [Converters](https://www.nuget.org/packages/Sarif.Converters/2.0.0-csd.2.beta.2018-10-10) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/2.0.0-csd.2.beta.2018-10-10)

* NEW:Add --sarif-version command to driver (to transform SARIF output to v1 format)
* BUG: Drop erroneous persistence of redaction tokens as files objects.
* API NON-BRK: Add `result.occurrenceCount` (denotes # of occurrences of an identical results within an analysisRun)
* API NON-BRK: Add `run.externalFiles` object to schema. Sync generally to OASIS TC schema.
* API BRK: `originalUriBaseIds` is now a dictionary of file locations, not strings.
* API BRK: Suffix `invocation.startTime`, `invocation.endTime`, `file.lastModifiedTime` and `notification.time` with Utc (`startTimeUtc`, `endTimeUtc`, etc.).
* API BRK: `threadflowLocation.timestamp` renamed to `executionTimeUtc`.
* API BRK: `versionControlDetails.timestamp` renamed to `asOfTimeUtc`.
* API BRK: `versionControlDetails.uri` renamed to `repositoryUri`.
* API BRK: `versionControlDetails.tag` renamed to `revisionTag`
* API BRK: `exception.message` type converted from string to message object.
* API BRK: `file.hashes` is now a string/string dictionary, not an array of `hash` objects (the type for which is deleted)
* API BRK: `run.instanceGuid`, `run.correlationGuid`, `run.logicalId`, `run.description` combined into new `runAutomationDetails` object instance defined at `run.id`.
* API BRK: `run.automationLogicalId` subsumed by `run.aggregateIds`, an array of `runAutomationDetails` objects.
* API BRK: Remove `threadFlowLocation.step`
* API BRK: `invocation.workingDirectory` is now a FileLocation object (and not a URI expressed as a string)

## **v2.0.0-csd.1.0.2** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/2.0.0-csd.1.0.2) | [Driver](https://www.nuget.org/packages/Sarif.Driver/2.0.0-csd.1.0.2) | [Converters](https://www.nuget.org/packages/Sarif.Converters/2.0.0-csd.1.0.2) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/2.0.0-csd.1.0.2)

* BUG: In result matching algorithm, an empty or null previous log no longer causes a NullReferenceException.
* BUG: In result matching algorithm, duplicate data is no longer incorrectly detected across files. Also: changed a "NotImplementedException" to the correct "InvalidOperationException".

## **v2.0.0-csd.1.0.1** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/2.0.0-csd.1.0.1) | [Driver](https://www.nuget.org/packages/Sarif.Driver/2.0.0-csd.1.0.1) | [Converters](https://www.nuget.org/packages/Sarif.Converters/2.0.0-csd.1.0.1) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/2.0.0-csd.1.0.1)

* API BREAKING CHANGE: Fix weakly typed CreateNotification calls and make API more strongly typed
* API BREAKING CHANGE: Rename OptionallyEmittedData.ContextCodeSnippets to ContextRegionSnippets
* API BREAKING CHANGE: Eliminate result.ruleMessageId (in favor of result.message.messageId)

## **v2.0.0-csd.1** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/2.0.0-csd.1) | [Driver](https://www.nuget.org/packages/Sarif.Driver/2.0.0-csd.1) | [Converters](https://www.nuget.org/packages/Sarif.Converters/2.0.0-csd.1) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/2.0.0-csd.1)

* Convert object model to conform to SARIF v2 CSD.1 draft specification
* Distinguish textual vs. binary file persistence in rewrite option (and allow for both in multitool rewrite verb)
* NOTE: the change above introduces a command-line breaking change. --persist-file-contents is now renamed to --insert
* Add ComprehensiveRegionProperties, RegionSnippets and ContextCodeSnippets as possible qualifier to --insert option
* Provide SARIF v1.0 object model and v1 <-> v2 transformation API

## **v1.7.5** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/1.7.5) | [Driver](https://www.nuget.org/packages/Sarif.Driver/1.7.5) | [Converters](https://www.nuget.org/packages/Sarif.Converters/1.7.5) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/1.7.5)

* Disabling skimmers text fix
* Fix a serialization bug with strings in a PropertyBag (not correctly escaped after a reserializing the data structure).
* Multitool improvements--added "rebaseUri" and "absoluteUri" tasks, which will either make the URIs in a SARIF log relative to some base URI, or take base URIs stored in SARIF and make the URIs absolute again.
* Added a "processing pipeline" model to the SARIF SDK in order to allow easy chaining of operations on SARIF logs (like making all URIs relative/absolute).

## **v1.7.4** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/1.7.4) | [Driver](https://www.nuget.org/packages/Sarif.Driver/1.7.4) | [Converters](https://www.nuget.org/packages/Sarif.Converters/1.7.4) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/1.7.4)

* Platform Specific Tooling Text Fix
* Skimmers can now be disabled via the configuration file
* The Driver will now pull configuration from a default location to allow for easier re-packaging of tools with custom configurations

## **v1.7.3** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/1.7.3) | [Driver](https://www.nuget.org/packages/Sarif.Driver/1.7.3) | [Converters](https://www.nuget.org/packages/Sarif.Converters/1.7.3) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/1.7.3)

* Make SupportedPlatform a first class concept for skimmers
* Rename --pretty argument to --pretty-print

## **v1.7.2** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/1.7.2) | [Driver](https://www.nuget.org/packages/Sarif.Driver/1.7.2) | [Converters](https://www.nuget.org/packages/Sarif.Converters/1.7.2) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/1.7.2)

* Update Multitool nuget package build
* Enable "pretty print" .sarif formatting via --pretty argument
* Code sign 3rd party dependency assemblies (CommandLineParser, CsvHelper, Newtonsoft.Json)
* Remove -beta flag from Driver and Multitool packages

## **v1.7.1** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/1.7.1) | [Driver](https://www.nuget.org/packages/Sarif.Driver/1.7.1) | [Converters](https://www.nuget.org/packages/Sarif.Converters/1.7.1) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/1.7.1)

* Update nuget package build

## **v1.7.0** [Sdk](https://www.nuget.org/packages/Sarif.Sdk/1.7.0) | [Driver](https://www.nuget.org/packages/Sarif.Driver/1.7.0) | [Converters](https://www.nuget.org/packages/Sarif.Converters/1.7.0) | [Multitool](https://www.nuget.org/packages/Sarif.Multitool/1.7.0)

* Security and accessibility clean-up
* TSLint converter fixes
* Provide .NET core version
* VSIX improvements (including auto-expansion of file contents persisted to SARIF logs)

## **v1.6.0** [Driver](https://www.nuget.org/packages/Sarif.Driver/1.6.0) | [SDK](https://www.nuget.org/packages/Sarif.Sdk/1.6.0)

* Enable persistence of base64-encoded file contents via SarifLogger.
* Rename AnalyzeOptions.ComputeTargetsHash to ComputeFileHashes
* Fix bug in Semmle conversion (crash on embedded file:// scheme links)

## **v1.5.47** [Driver](https://www.nuget.org/packages/Sarif.Driver/1.5.47) | [SDK](https://www.nuget.org/packages/Sarif.Sdk/1.5.47)

* Enable converter plugins
* Adjust RuntimeConditions enum so that `command line parse` error is 0x1.

## **v1.5.46** [Driver](https://www.nuget.org/packages/Sarif.Driver/1.5.46) | [SDK](https://www.nuget.org/packages/Sarif.Sdk/1.5.46)

* Resolved crash deserializing empty property bags

## **v1.5.45** [Driver](https://www.nuget.org/packages/Sarif.Driver/1.5.45) | [SDK](https://www.nuget.org/packages/Sarif.Sdk/1.5.45)

* Track RuntimeConditions.OneOrMoreWarnings|ErrorsFired in RuleUtilities.BuildResult

## **v1.5.44** [Driver](https://www.nuget.org/packages/Sarif.Driver/1.5.44) | [SDK](https://www.nuget.org/packages/Sarif.Sdk/1.5.44)

* Update default AnalyzeCommandBase behavior to utilize rich return code, if specified.

## **v1.5.43** [Driver](https://www.nuget.org/packages/Sarif.Driver/1.5.43) | [SDK](https://www.nuget.org/packages/Sarif.Sdk/1.5.43)

* Expose EntryPointUtilities helpers as public

## **v1.5.42** [Driver](https://www.nuget.org/packages/Sarif.Driver/1.5.42) | [SDK](https://www.nuget.org/packages/Sarif.Sdk/1.5.42)

* Add EntryPointUtilities class that provides response file injection assistance
* Rich return code support

## **v1.5.41** [Driver](https://www.nuget.org/packages/Sarif.Driver/1.5.41) | [SDK](https://www.nuget.org/packages/Sarif.Sdk/1.5.41)

* Control invocation property logging

## **v1.5.40** [Driver](https://www.nuget.org/packages/Sarif.Driver/1.5.40) | [SDK](https://www.nuget.org/packages/Sarif.Sdk/1.5.40)

* Add JSON settings persistence
* Populate context objects from configuration file argument

## **v1.5.39** [Driver](https://www.nuget.org/packages/Sarif.Driver/1.5.39) | [SDK](https://www.nuget.org/packages/Sarif.Sdk/1.5.39)

* Loosen requirement to explicitly provide --config argument for default configuration
* Convert Semmle embedded links to related locations
* Add File/Open of Semmle CSV to VS add-ing
* Eliminate redundant output of notifications
* Update FileSpecifier to resolve patternts such as File* properly

## **v1.5.38** [Driver](https://www.nuget.org/packages/Sarif.Driver/1.5.38) | [SDK](https://www.nuget.org/packages/Sarif.Sdk/1.5.38)

* Preliminary Semmle converter

## **v1.5.37** [Driver](https://www.nuget.org/packages/Sarif.Driver/1.5.37) | [SDK](https://www.nuget.org/packages/Sarif.Sdk/1.5.37)

* Further refinements to output on analysis completion.

## **v1.5.36** [Driver](https://www.nuget.org/packages/Sarif.Driver/1.5.36) | [SDK](https://www.nuget.org/packages/Sarif.Sdk/1.5.36)

* Provide better reporting for non-fatal messages.

## **v1.5.35** [Driver](https://www.nuget.org/packages/Sarif.Driver/1.5.35) | [SDK](https://www.nuget.org/packages/Sarif.Sdk/1.5.35)

* Add `configuration` member to rule objects

## **v1.5.34** [Driver](https://www.nuget.org/packages/Sarif.Driver/1.5.34) | [SDK](https://www.nuget.org/packages/Sarif.Sdk/1.5.34)

* Update schema for `annotations` object required properties

## **v1.5.33** [Driver](https://www.nuget.org/packages/Sarif.Driver/1.5.33) | [SDK](https://www.nuget.org/packages/Sarif.Sdk/1.5.33)

* Resolve crash generating `not applicable` messages

## **v1.5.32** [Driver](https://www.nuget.org/packages/Sarif.Driver/1.5.32) | [SDK](https://www.nuget.org/packages/Sarif.Sdk/1.5.32)

* Add `annotations` member to annotatedCodeLocation object.
* Rename annotatedCodeLocation `variables` member to `state`
* Rename annotatedCodeLocation `parameters` member to `values`

## **v1.5.31** [Driver](https://www.nuget.org/packages/Sarif.Driver/1.5.31) | [SDK](https://www.nuget.org/packages/Sarif.Sdk/1.5.31)

* API BREAKING CHANGE: RuleUtilities.BuildResult no longer automatically prepends the target file path to the list of FormattedRuleMessage.Arguments array in the Result object being built.

## **v1.5.30** [Driver](https://www.nuget.org/packages/Sarif.Driver/1.5.30) | [SDK](https://www.nuget.org/packages/Sarif.Sdk/1.5.30)

* Add static helper method `AnalyzeCommandBase.LogToolNotification`.

## **v1.5.29** [Driver](https://www.nuget.org/packages/Sarif.Driver/1.5.29) | [SDK](https://www.nuget.org/packages/Sarif.Sdk/1.5.29)

* Add `--quiet` option to suppress console output.

## **v1.5.28** [Driver](https://www.nuget.org/packages/Sarif.Driver/1.5.28) | [SDK](https://www.nuget.org/packages/Sarif.Sdk/1.5.28)

* API BREAKING change: rename PropertyBagDictionary to PropertiesDictionary
* Add `functionReturn` to annotatedCodeLocation.kind
* Remove `source`, `sink` and `sanitizer` from annotatedCodeLocation.kind
* Add `taint` enum to annotatedCodeLocation with values `source`, `sink` and `sanitizer`
* Add `parameters` and `variables` members to annotatedCodeLocation
* Rename annotatedCodeLocation.callee member to `target`
* Rename annotatedCodeLocation.calleeKey member to `targetKey`

## **v1.5.27** [Driver](https://www.nuget.org/packages/Sarif.Driver/1.5.27) | [SDK](https://www.nuget.org/packages/Sarif.Sdk/1.5.27)

* Ship checked in CommandLine.dll in order to allow this `beta` NuGet component to ship in Driver non-beta release

## **v1.5.26** [Driver](https://www.nuget.org/packages/Sarif.Driver/1.5.26) | [SDK](https://www.nuget.org/packages/Sarif.Sdk/1.5.26)  

* API BREAKING change on SarifLogger to explicitly specify hash computation for all files  
* SarifLogger now automatically persists file data for all URIs through format  
* Add run.stableId, a consistent run-over-run log identifier  
* Add annotatedCodeLocation.callee and annotatedCodeLocation.calleeKey for annotation call sites  
* Add invocation.responseFiles to capture response file contents
* Drop .NET framework dependency to 4.5 (from 4.5.1)

## **v1.5.25** [Driver](https://www.nuget.org/packages/Sarif.Driver/1.5.25) | [SDK](https://www.nuget.org/packages/Sarif.Sdk/1.5.25)

* NOTE: NON-BETA RELEASE
* Add a converter for Static Driver Verifier trace files
* Add SuppressedExternally to SuppressionStates enum

## **v1.5.24-beta** [Driver](https://www.nuget.org/packages/Sarif.Driver/1.5.24-beta) | [SDK](https://www.nuget.org/packages/Sarif.Sdk/1.5.24-beta)

* Permit annotatedCodeLocation.id to be a numeric value (in addition to a string)

## **v1.5.23-beta** [Driver](https://www.nuget.org/packages/Sarif.Driver/1.5.23-beta) | [SDK](https://www.nuget.org/packages/Sarif.Sdk/1.5.23-beta)

* Rename `codeSnippet` to `snippet`
* Remove requirement to specify `description` on code fixes
* Add `architecture` back to `run` object

## **v1.5.22-beta** [Driver](https://www.nuget.org/packages/Sarif.Driver/1.5.22-beta) | [SDK](https://www.nuget.org/packages/Sarif.Sdk/1.5.22-beta)

* Add suppressionStates enum (with a single current value, indicating `suppressedInSource`)
* Add `id` and `correlationId` as arguments to ResultLogJsonWriter.Initialize. Log `id` is populated with a generated guid by default.
* Add `sarifLoggerVersion` that identifies the SDK logger version used to produce a log file.
* Provide serialization of arbitrary JSON content to `properties` members.
* Move `tags` into properties (but provide top-level Tags member for setting/retrieving this data)
* Add annotatedCodeLocation.kind enum (with values such as `branch`, `declaration`, et al.)
* Update all converters to Sarif beta.5
* Add optional `id` to each result, to allow correlation with external data, annotations, work items, etc.
* Add flag to configure file hash computation to FileData.Create helper
* Add `uriBaseId` conceptual base URI to all format URI properties (to allow all URIs to be relative)
* Add `analysisTargetUri` to run object, for cases where a single target is associated with a run
* Add `threadId` to notification, annotatedCodeLocation and stackFrame.
* Rework files and logicalLocations dictionary to store discrete items (with parent keys), not arrays
* Add logicalLocationKey and fullyQualifiedLogicalLocationName to annotatedCodeLocation
* Add `id` and `essential` properties to annotatedCodeLocation
* Rename `toolFingerprint` to `toolFingerprintContribution`
* Add baselineId. Rename `correlationId` to `automationId`
* Add `physicalLocation` property to notification

## **v1.5.21-beta** [Driver](https://www.nuget.org/packages/Sarif.Driver/1.5.21-beta) | [SDK](https://www.nuget.org/packages/Sarif.Sdk/1.5.21-beta)

* Persist mime-type for files in SarifLogger
* Remove stack persistence for configuration notification exceptions
* Reclassify `could not parse target` as a configuration notification
* Fix diffing visitor to diff using value type semantics rather than by reference equality

## **v1.5.20-beta** [Driver](https://www.nuget.org/packages/Sarif.Driver/1.5.20-beta) | [SDK](https://www.nuget.org/packages/Sarif.Sdk/1.5.20-beta)

* Rename Microsoft.CodeAnalysis.Sarif.Sdk namespace to Microsoft.CodeAnalysis.Sarif
* Rename Microsoft.CodeAnalysis.Sarif.Driver namespace to Microsoft.CodeAnalysis.Driver
* Eliminate some tool version details. Add SarifLogger version as tool property

## **v1.5.19-beta** [Driver](https://www.nuget.org/packages/Sarif.Driver/1.5.19-beta) | [SDK](https://www.nuget.org/packages/Sarif.Sdk/1.5.19-beta)

* Moved SarifLogger and its dependencies from driver to SDK package
* Include this file and JSON schema in packages
