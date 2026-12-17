namespace System.Reflection.PortableExecutable;

internal readonly struct DirectoryEntry
{
	public readonly int RelativeVirtualAddress = 0;

	public readonly int Size = 0;

	internal DirectoryEntry(ref PEBinaryReader reader)
	{
	}
}
