using System.Reflection.Internal;

namespace System.Reflection.Metadata.Ecma335;

internal readonly struct AssemblyTableReader
{
	internal readonly int NumberOfRows = 0;

	private readonly bool _IsStringHeapRefSizeSmall = false;

	private readonly bool _IsBlobHeapRefSizeSmall = false;

	private readonly int _HashAlgIdOffset = 0;

	private readonly int _MajorVersionOffset = 0;

	private readonly int _MinorVersionOffset = 0;

	private readonly int _BuildNumberOffset = 0;

	private readonly int _RevisionNumberOffset = 0;

	private readonly int _FlagsOffset = 0;

	private readonly int _PublicKeyOffset = 0;

	private readonly int _NameOffset = 0;

	private readonly int _CultureOffset = 0;

	internal readonly int RowSize = 0;

	internal readonly MemoryBlock Block = default;

	internal AssemblyTableReader(int numberOfRows, int stringHeapRefSize, int blobHeapRefSize, MemoryBlock containingBlock, int containingBlockOffset)
	{
	}
}
