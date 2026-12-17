namespace System.Reflection.PortableExecutable;

internal sealed class PEHeader
{
	private readonly PEMagic Magic;

	private readonly byte MajorLinkerVersion;

	private readonly byte MinorLinkerVersion;

	private readonly int SizeOfCode;

	private readonly int SizeOfInitializedData;

	private readonly int SizeOfUninitializedData;

	private readonly int AddressOfEntryPoint;

	private readonly int BaseOfCode;

	private readonly int BaseOfData;

	private readonly ulong ImageBase;

	private readonly int SectionAlignment;

	private readonly int FileAlignment;

	private readonly ushort MajorOperatingSystemVersion;

	private readonly ushort MinorOperatingSystemVersion;

	private readonly ushort MajorImageVersion;

	private readonly ushort MinorImageVersion;

	private readonly ushort MajorSubsystemVersion;

	private readonly ushort MinorSubsystemVersion;

	private readonly int SizeOfHeaders;

	private readonly uint CheckSum;

	private readonly Subsystem Subsystem;

	private readonly DllCharacteristics DllCharacteristics;

	private readonly ulong SizeOfStackReserve;

	private readonly ulong SizeOfStackCommit;

	private readonly ulong SizeOfHeapReserve;

	private readonly ulong SizeOfHeapCommit;

	private readonly int NumberOfRvaAndSizes;

	private readonly DirectoryEntry ExportTableDirectory;

	private readonly DirectoryEntry ImportTableDirectory;

	private readonly DirectoryEntry ResourceTableDirectory;

	private readonly DirectoryEntry ExceptionTableDirectory;

	private readonly DirectoryEntry CertificateTableDirectory;

	private readonly DirectoryEntry BaseRelocationTableDirectory;

	private readonly DirectoryEntry CopyrightTableDirectory;

	private readonly DirectoryEntry GlobalPointerTableDirectory;

	private readonly DirectoryEntry ThreadLocalStorageTableDirectory;

	private readonly DirectoryEntry LoadConfigTableDirectory;

	private readonly DirectoryEntry BoundImportTableDirectory;

	private readonly DirectoryEntry ImportAddressTableDirectory;

	private readonly DirectoryEntry DelayImportTableDirectory;

	public int SizeOfImage { get; }

	public DirectoryEntry DebugTableDirectory { get; }

	public DirectoryEntry CorHeaderTableDirectory { get; }

	internal PEHeader(ref PEBinaryReader reader)
	{
	}
}
