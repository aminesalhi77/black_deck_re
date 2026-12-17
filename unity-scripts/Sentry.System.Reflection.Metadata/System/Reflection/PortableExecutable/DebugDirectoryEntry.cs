namespace System.Reflection.PortableExecutable;

internal readonly struct DebugDirectoryEntry
{
	private readonly ushort MajorVersion = 0;

	public uint Stamp { get; } = 0u;

	public ushort MinorVersion { get; } = 0;

	public DebugDirectoryEntryType Type { get; } = DebugDirectoryEntryType.Unknown;

	public int DataSize { get; } = 0;

	public int DataRelativeVirtualAddress { get; } = 0;

	public int DataPointer { get; } = 0;

	public bool IsPortableCodeView => false;

	public DebugDirectoryEntry(uint stamp, ushort majorVersion, ushort minorVersion, DebugDirectoryEntryType type, int dataSize, int dataRelativeVirtualAddress, int dataPointer)
	{
	}
}
