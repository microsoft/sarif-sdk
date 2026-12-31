// Copyright (c) Microsoft. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.

using System;
using System.Collections.Generic;
using System.Threading.Tasks;

using FluentAssertions;

using Microsoft.CodeAnalysis.Sarif;

using Xunit;

namespace Microsoft.CodeAnalysis.Test.UnitTests.Sarif.Core
{
    public class ArtifactLocationTests
    {
        private const string ProjectRootBaseId = "PROJECT_ROOT";
        private const string SourceRootBaseId = "SOURCE_ROOT";

        [Fact]
        public void TryReconstructAbsoluteUri_WhenInputUriIsNull_ReturnsFalse()
        {
            var artifactLocation = new ArtifactLocation();

            bool wasResolved = artifactLocation.TryReconstructAbsoluteUri(originalUriBaseIds: null, out Uri resolvedUri);

            wasResolved.Should().BeFalse();
            resolvedUri.Should().BeNull();
        }

        [Fact]
        public void TryReconstructAbsoluteUri_WhenInputUriIsAbsolute_ReturnsTrueWithInputUri()
        {
            var artifactLocation = new ArtifactLocation
            {
                Uri = new Uri("http://example.com", UriKind.Absolute)
            };

            bool wasResolved = artifactLocation.TryReconstructAbsoluteUri(originalUriBaseIds: null, out Uri resolvedUri);

            wasResolved.Should().BeTrue();
            resolvedUri.Should().Be(artifactLocation.Uri);
        }

        [Fact]
        public void TryReconstructAbsoluteUri_WhenInputUriResolvesDirectly_ReturnsTrueWithResolvedUri()
        {
            var artifactLocation = new ArtifactLocation
            {
                Uri = new Uri("README.md", UriKind.Relative),
                UriBaseId = ProjectRootBaseId
            };

            var originalUriBaseIds = new Dictionary<string, ArtifactLocation>
            {
                [ProjectRootBaseId] = new ArtifactLocation
                {
                    Uri = new Uri("file://c:/code/sarif-sdk/", UriKind.Absolute)
                }
            };

            bool wasResolved = artifactLocation.TryReconstructAbsoluteUri(originalUriBaseIds, out Uri resolvedUri);

            wasResolved.Should().BeTrue();
            resolvedUri.Should().Be(new Uri("file://c:/code/sarif-sdk/README.md", UriKind.Absolute));
        }

        [Fact]
        public void TryReconstructAbsoluteUri_WhenInputResolvesIndirectly_ReturnsTrueWithResolvedUri()
        {
            var artifactLocation = new ArtifactLocation
            {
                Uri = new Uri("Sarif/CopyrightNotice.txt", UriKind.Relative),
                UriBaseId = SourceRootBaseId
            };

            var originalUriBaseIds = new Dictionary<string, ArtifactLocation>
            {
                [ProjectRootBaseId] = new ArtifactLocation
                {
                    Uri = new Uri("file://c:/code/sarif-sdk/", UriKind.Absolute)
                },

                [SourceRootBaseId] = new ArtifactLocation
                {
                    Uri = new Uri("src/", UriKind.Relative),
                    UriBaseId = ProjectRootBaseId
                }
            };

            bool wasResolved = artifactLocation.TryReconstructAbsoluteUri(originalUriBaseIds, out Uri resolvedUri);

            wasResolved.Should().BeTrue();
            resolvedUri.Should().Be(new Uri("file://c:/code/sarif-sdk/src/Sarif/CopyrightNotice.txt", UriKind.Absolute));
        }

        [Fact]
        public void TryReconstructAbsoluteUri_WhenChainedUriBaseIdIsAbsent_ReturnsFalse()
        {
            var artifactLocation = new ArtifactLocation
            {
                Uri = new Uri("Sarif/CopyrightNotice.txt", UriKind.Relative),
                UriBaseId = SourceRootBaseId
            };

            var originalUriBaseIds = new Dictionary<string, ArtifactLocation>
            {
                [SourceRootBaseId] = new ArtifactLocation
                {
                    Uri = new Uri("src/", UriKind.Relative),
                    UriBaseId = ProjectRootBaseId // But originalUriBaseIds[ProjectRootBaseId] is absent.
                }
            };

            bool wasResolved = artifactLocation.TryReconstructAbsoluteUri(originalUriBaseIds, out Uri resolvedUri);

            wasResolved.Should().BeFalse();
        }

        [Fact]
        public void TryReconstructAbsoluteUri_WhenChainedUriIsAbsent_ReturnsFalse()
        {
            var artifactLocation = new ArtifactLocation
            {
                Uri = new Uri("Sarif/CopyrightNotice.txt", UriKind.Relative),
                UriBaseId = SourceRootBaseId
            };

            var originalUriBaseIds = new Dictionary<string, ArtifactLocation>
            {
                [ProjectRootBaseId] = new ArtifactLocation
                {
                    Description = new Message
                    {
                        Text = "The root of the project."
                    }
                    // But Uri is absent.
                },

                [SourceRootBaseId] = new ArtifactLocation
                {
                    Uri = new Uri("src/", UriKind.Relative),
                    UriBaseId = ProjectRootBaseId // But originalUriBaseIds[ProjectRootBaseId] is absent.
                }
            };

            bool wasResolved = artifactLocation.TryReconstructAbsoluteUri(originalUriBaseIds, out Uri resolvedUri);

            wasResolved.Should().BeFalse();
        }

        [Fact]
        public void TryReconstructAbsoluteUri_WhenBaseUriDoesNotEndWithSlash_EnsuresSlashIsPresent()
        {
            var artifactLocation = new ArtifactLocation
            {
                Uri = new Uri("src/Sarif/CopyrightNotice.txt", UriKind.Relative),
                UriBaseId = ProjectRootBaseId
            };

            var originalUriBaseIds = new Dictionary<string, ArtifactLocation>
            {
                [ProjectRootBaseId] = new ArtifactLocation
                {
                    // It's invalid SARIF for a base URI not to end with a slash, but we shouldn't
                    // fail to resolve a URI just because some tool didn't do that.
                    Uri = new Uri("file://c:/code/sarif-sdk"),
                    UriBaseId = ProjectRootBaseId
                }
            };

            bool wasResolved = artifactLocation.TryReconstructAbsoluteUri(originalUriBaseIds, out Uri resolvedUri);

            wasResolved.Should().BeTrue();
            resolvedUri.Should().Be(new Uri("file://c:/code/sarif-sdk/src/Sarif/CopyrightNotice.txt", UriKind.Absolute));
        }

        [Fact]
        public void TryReconstructAbsoluteUri_WhenRelativeUriEscapesBaseWithDotDot_ReturnsFalse()
        {
            AssertReconstructionFails(new Uri("../../../../Windows/System32/drivers/etc/hosts", UriKind.Relative));
        }

        [Fact]
        public void TryReconstructAbsoluteUri_WhenRelativeUriEscapesBaseWithSingleDotDot_ReturnsFalse()
        {
            AssertReconstructionFails(new Uri("../other.txt", UriKind.Relative));
        }

        [Fact]
        public void TryReconstructAbsoluteUri_WhenDotDotEscapesBaseThroughChainedBase_ReturnsFalse()
        {
            var artifactLocation = new ArtifactLocation
            {
                Uri = new Uri("../../../../other.txt", UriKind.Relative),
                UriBaseId = SourceRootBaseId
            };

            var originalUriBaseIds = new Dictionary<string, ArtifactLocation>
            {
                [ProjectRootBaseId] = new ArtifactLocation
                {
                    Uri = new Uri("file://c:/code/sarif-sdk/", UriKind.Absolute)
                },

                [SourceRootBaseId] = new ArtifactLocation
                {
                    Uri = new Uri("src/", UriKind.Relative),
                    UriBaseId = ProjectRootBaseId
                }
            };

            bool wasResolved = artifactLocation.TryReconstructAbsoluteUri(originalUriBaseIds, out Uri resolvedUri);

            wasResolved.Should().BeFalse();
            resolvedUri.Should().BeNull();
        }

        [Fact]
        public void TryReconstructAbsoluteUri_WhenDotDotStaysWithinBase_ReturnsTrueWithResolvedUri()
        {
            var artifactLocation = new ArtifactLocation
            {
                Uri = new Uri("src/../README.md", UriKind.Relative),
                UriBaseId = ProjectRootBaseId
            };

            var originalUriBaseIds = new Dictionary<string, ArtifactLocation>
            {
                [ProjectRootBaseId] = new ArtifactLocation
                {
                    Uri = new Uri("file://c:/code/sarif-sdk/", UriKind.Absolute)
                }
            };

            bool wasResolved = artifactLocation.TryReconstructAbsoluteUri(originalUriBaseIds, out Uri resolvedUri);

            wasResolved.Should().BeTrue();
            resolvedUri.Should().Be(new Uri("file://c:/code/sarif-sdk/README.md", UriKind.Absolute));
        }

        [Fact]
        public async Task TryReconstructAbsoluteUri_WhenUriBaseIdsFormCycle_ReturnsFalse()
        {
            var artifactLocation = new ArtifactLocation
            {
                Uri = new Uri("a.txt", UriKind.Relative),
                UriBaseId = "A"
            };

            var originalUriBaseIds = new Dictionary<string, ArtifactLocation>
            {
                ["A"] = new ArtifactLocation { Uri = new Uri("a/", UriKind.Relative), UriBaseId = "B" },
                ["B"] = new ArtifactLocation { Uri = new Uri("b/", UriKind.Relative), UriBaseId = "A" },
            };

            Uri resolvedUri = null;
            var task = Task.Run(() => artifactLocation.TryReconstructAbsoluteUri(originalUriBaseIds, out resolvedUri));

            Task completed = await Task.WhenAny(task, Task.Delay(TimeSpan.FromSeconds(10)));
            completed.Should().BeSameAs(task, "resolution must terminate");
            (await task).Should().BeFalse();
            resolvedUri.Should().BeNull();
        }

        [Fact]
        public void TryReconstructAbsoluteUri_WhenDotDotEscapesIntermediateBase_ReturnsFalse()
        {
            var artifactLocation = new ArtifactLocation
            {
                Uri = new Uri("../README.md", UriKind.Relative),
                UriBaseId = SourceRootBaseId
            };

            var originalUriBaseIds = new Dictionary<string, ArtifactLocation>
            {
                [ProjectRootBaseId] = new ArtifactLocation
                {
                    Uri = new Uri("file://c:/code/sarif-sdk/", UriKind.Absolute)
                },

                [SourceRootBaseId] = new ArtifactLocation
                {
                    Uri = new Uri("src/", UriKind.Relative),
                    UriBaseId = ProjectRootBaseId
                }
            };

            bool wasResolved = artifactLocation.TryReconstructAbsoluteUri(originalUriBaseIds, out Uri resolvedUri);

            wasResolved.Should().BeFalse();
            resolvedUri.Should().BeNull();
        }

        [Fact]
        public void TryReconstructAbsoluteUri_WhenDotDotEscapesToSiblingWithSharedPrefix_ReturnsFalse()
        {
            AssertReconstructionFails(new Uri("../sarif-sdk-other/other.txt", UriKind.Relative));
        }

        [Fact]
        public void TryReconstructAbsoluteUri_WhenQueryHidesDotDotEscape_ReturnsFalse()
        {
            AssertReconstructionFails(new Uri("a.txt?/../../../other.txt", UriKind.Relative));
        }

        [Fact]
        public void TryReconstructAbsoluteUri_WhenNonFileBaseHasQueryDotSegments_ReturnsFalse()
        {
            var artifactLocation = new ArtifactLocation { Uri = new Uri("a?/../../outside.txt", UriKind.Relative), UriBaseId = "ROOT" };
            var originalUriBaseIds = new Dictionary<string, ArtifactLocation>
            {
                ["ROOT"] = new ArtifactLocation { Uri = new Uri("https://host/scan/root/", UriKind.Absolute) }
            };

            artifactLocation.TryReconstructAbsoluteUri(originalUriBaseIds, out _).Should().BeFalse();
        }

        [Fact]
        public void TryReconstructAbsoluteUri_WhenEncodedBackslashPrecedesQueryDotSegments_ReturnsFalse()
        {
            var artifactLocation = new ArtifactLocation { Uri = new Uri("a%5Cb?/../../x", UriKind.Relative), UriBaseId = "ROOT" };
            var originalUriBaseIds = new Dictionary<string, ArtifactLocation>
            {
                ["ROOT"] = new ArtifactLocation { Uri = new Uri("file:///r/", UriKind.Absolute) }
            };

            artifactLocation.TryReconstructAbsoluteUri(originalUriBaseIds, out _).Should().BeFalse();
        }

        [Fact]
        public void TryReconstructAbsoluteUri_WhenEncodedBackslashEscapesBase_ReturnsFalse()
        {
            AssertReconstructionFails(new Uri("..%5C..%5Cother.txt", UriKind.Relative));
        }

        [Fact]
        public void TryReconstructAbsoluteUri_WhenEncodedSlashEscapesBase_ReturnsFalse()
        {
            AssertReconstructionFails(new Uri("..%2F..%2Fother.txt", UriKind.Relative));
        }

        [Fact]
        public void TryReconstructAbsoluteUri_WhenBaseHasQuery_ReturnsFalse()
        {
            TryResolve("https://example.com/root/?x=1", "a.txt", out _).Should().BeFalse();
        }

        [Fact]
        public void TryReconstructAbsoluteUri_WhenBaseHasFragment_ReturnsFalse()
        {
            TryResolve("https://example.com/root/#x", "a.txt", out _).Should().BeFalse();
        }

        [Fact]
        public void TryReconstructAbsoluteUri_WhenBaseIsHttp_ResolvesWithinAndRejectsEscape()
        {
            TryResolve("https://example.com/repo/", "src/a.cs", out Uri resolvedUri).Should().BeTrue();
            resolvedUri.Should().Be(new Uri("https://example.com/repo/src/a.cs"));

            TryResolve("https://example.com/repo/", "../other/a.cs", out _).Should().BeFalse();
        }

        [Fact]
        public void TryReconstructAbsoluteUri_WhenBaseIsDriveRoot_ResolvesWithinRoot()
        {
            TryResolve("file:///c:/", "code/a.cs", out Uri resolvedUri).Should().BeTrue();
            resolvedUri.Should().Be(new Uri("file:///c:/code/a.cs"));

            // Dot-dot segments cannot climb above a drive root.
            TryResolve("file:///c:/", "../a.cs", out resolvedUri).Should().BeTrue();
            resolvedUri.Should().Be(new Uri("file:///c:/a.cs"));
        }

        [Fact]
        public void TryReconstructAbsoluteUri_WhenBaseIsUncShare_ResolvesWithinAndRejectsEscape()
        {
            TryResolve("file://server/share/", "code/a.cs", out Uri resolvedUri).Should().BeTrue();
            resolvedUri.Should().Be(new Uri("file://server/share/code/a.cs"));

            TryResolve("file://server/share/", "../other/a.cs", out _).Should().BeFalse();
        }

        private static bool TryResolve(string baseUri, string relativeUri, out Uri resolvedUri)
        {
            var artifactLocation = new ArtifactLocation
            {
                Uri = new Uri(relativeUri, UriKind.Relative),
                UriBaseId = ProjectRootBaseId
            };

            var originalUriBaseIds = new Dictionary<string, ArtifactLocation>
            {
                [ProjectRootBaseId] = new ArtifactLocation { Uri = new Uri(baseUri, UriKind.Absolute) }
            };

            return artifactLocation.TryReconstructAbsoluteUri(originalUriBaseIds, out resolvedUri);
        }

        private static void AssertReconstructionFails(Uri escapingRelativeUri)
        {
            var artifactLocation = new ArtifactLocation
            {
                Uri = escapingRelativeUri,
                UriBaseId = ProjectRootBaseId
            };

            var originalUriBaseIds = new Dictionary<string, ArtifactLocation>
            {
                [ProjectRootBaseId] = new ArtifactLocation
                {
                    Uri = new Uri("file://c:/code/sarif-sdk/", UriKind.Absolute)
                }
            };

            bool wasResolved = artifactLocation.TryReconstructAbsoluteUri(originalUriBaseIds, out Uri resolvedUri);

            wasResolved.Should().BeFalse();
            resolvedUri.Should().BeNull();
        }

        [Fact]
        public void ToLocation_ProducesExpectedLocationObject()
        {
            const string SourceFile = "src/Sarif/Core/ArtifactLocation.cs";

            var artifactLocation = new ArtifactLocation
            {
                Uri = new Uri(SourceFile, UriKind.Relative)
            };

            var location = artifactLocation.ToLocation(lineNumber: 12, column: 9, length: 14, offset: 140);

            PhysicalLocation physicalLocation = location.PhysicalLocation;
            physicalLocation.ArtifactLocation.Uri.OriginalString.Should().Be(SourceFile);

            Region region = physicalLocation.Region;
            region.StartLine.Should().Be(12);
            region.StartColumn.Should().Be(9);
            region.EndColumn.Should().Be(23);
            region.CharOffset.Should().Be(140);
            region.CharLength.Should().Be(14);
        }
    }
}
