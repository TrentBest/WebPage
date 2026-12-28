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

        while (!destination.IsEmpty)
        {
            var bytesRead = stream.Read(destination);
            if (bytesRead == 0)
                throw new EndOfStreamException(
                    "The binary stream ended before the requested buffer was filled.");

            if (bytesRead < 0 || bytesRead > destination.Length)
                throw new IOException(
                    $"The binary stream returned an invalid read count ({bytesRead}) for a buffer of {destination.Length} bytes.");

            destination = destination[bytesRead..];
        }
    }
}
#endif
