using System.Buffers.Binary;
using TheSingularityWorkshop.FSM_Serialization;
using TheSingularityWorkshop.Workshop.IO;
using Xunit;

namespace SingularityHub.Tests;

public sealed class WorkshopIoTests
{
    [Fact]
    public void BinaryPackAndUnpackCanShareAStream()
    {
        var value = new TestValue(42);
        using var stream = new StreamBinaryStream(new MemoryStream());

        value.Pack(stream);
        stream.Position = 0;

        var restored = new TestValue();
        restored.Unpack(stream);

        Assert.Equal(42, restored.Value);
    }

    [Fact]
    public void FileSystemCanBeExercisedWithoutThePhysicalFileSystem()
    {
        var files = new InMemoryFileSystem();

        using (var writer = files.OpenWrite("state.bin"))
        {
            writer.Write(new byte[] { 1, 2, 3, 4 });
            writer.Flush();
        }

        Assert.True(files.Exists("state.bin"));

        using var reader = files.OpenRead("state.bin");
        Assert.False(reader.CanWrite);
        var buffer = new byte[4];
        Assert.Equal(4, reader.Read(buffer));
        Assert.Equal(new byte[] { 1, 2, 3, 4 }, buffer);
    }

    [Fact]
    public void BinaryStreamCanPipeBytesBetweenCanonicalMemoryStreams()
    {
        using var source = new MemoryBinaryStream(new byte[] { 9, 8, 7, 6 });
        using var destination = new MemoryBinaryStream();

        var buffer = new byte[2];
        int read;
        while ((read = source.Read(buffer)) > 0)
            destination.Write(buffer.AsSpan(0, read));

        Assert.Equal(new byte[] { 9, 8, 7, 6 }, destination.ToArray());
    }

    private sealed class TestValue : IBinaryPackable, IBinaryUnpackable
    {
        public TestValue() { }
        public TestValue(int value) => Value = value;
        public int Value { get; private set; }

        public void Pack(IBinaryStream stream)
        {
            Span<byte> bytes = stackalloc byte[4];
            BinaryPrimitives.WriteInt32LittleEndian(bytes, Value);
            stream.Write(bytes);
        }

        public void Unpack(IBinaryStream stream)
        {
            Span<byte> bytes = stackalloc byte[4];
            if (stream.Read(bytes) != bytes.Length)
                throw new EndOfStreamException();
            Value = BinaryPrimitives.ReadInt32LittleEndian(bytes);
        }
    }
}
