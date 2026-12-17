namespace System.Reflection.PortableExecutable;

internal sealed class CorHeader
{
	private readonly ushort MajorRuntimeVersion;

	private readonly ushort MinorRuntimeVersion;

	private readonly CorFlags Flags;

	private readonly int EntryPointTokenOrRelativeVirtualAddress;

	private readonly DirectoryEntry ResourcesDirectory;

	private readonly DirectoryEntry StrongNameSignatureDirectory;

	private readonly DirectoryEntry CodeManagerTableDirectory;

	private readonly DirectoryEntry VtableFixupsDirectory;

	private readonly DirectoryEntry ExportAddressTableJumpsDirectory;

	private readonly DirectoryEntry ManagedNativeHeaderDirectory;

	public DirectoryEntry MetadataDirectory { get; }

	internal CorHeader(ref PEBinaryReader reader)
	{
	}
}
