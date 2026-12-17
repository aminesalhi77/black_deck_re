namespace System.Reflection.PortableExecutable;

[IsReadOnly]
internal struct DirectoryEntry
{
	public readonly int RelativeVirtualAddress; //Field offset: 0x0
	public readonly int Size; //Field offset: 0x4

	internal DirectoryEntry(ref PEBinaryReader reader) { }

}

