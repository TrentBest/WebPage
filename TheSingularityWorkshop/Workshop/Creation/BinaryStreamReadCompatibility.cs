#if !WORKSHOP_USE_REPOSITORY_SOURCES
using System;
using System.IO;
using TheSingularityWorkshop.FSM_Serialization;

namespace TheSingularityWorkshop.Workshop.Creation;

/// <summary>
/// Compatibility shim for the published FSM_Serialization 1.0.0 package,
/// which predates the shared ReadExactly extension. Remove when the minimum
/// package version is raised to a release that contains that extension.
/// Source-integration builds use the package implementation directly.
/// </summary>
internal static class BinaryStreamReadCompatibility
{
    public static void ReadExactly(this IBinaryStream stream, Span<byte> destination)
    {
        ArgumentNullException.ThrowIfNull(stream);

        var offset = 0;
        while (offset < destination.Length)
        {
            var read = stream.Read(destination[offset..]);
            if (read <= 0)
                throw new EndOfStreamException();

            offset += read;
        }
    }
}
#endif
