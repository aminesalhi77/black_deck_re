using System.Reflection.Internal;

namespace System.Reflection.Metadata.Ecma335;

internal readonly struct AssemblyRefTableReader
{
	internal readonly int NumberOfNonVirtualRows = 0;

	internal readonly int NumberOfVirtualRows = 0;

	private readonly bool _IsStringHeapRefSizeSmall = false;

	private readonly bool _IsBlobHeapRefSizeSmall = false;

	private readonly int _MajorVersionOffset = 0;

	private readonly int _MinorVersionOffset = 0;

	private readonly int _BuildNumberOffset = 0;

	private readonly int _RevisionNumberOffset = 0;

	private readonly int _FlagsOffset = 0;

	private readonly int _PublicKeyOrTokenOffset = 0;

	private readonly int _NameOffset = 0;

	private readonly int _CultureOffset = 0;

	private readonly int _HashValueOffset = 0;

	internal readonly int RowSize = 0;

	internal readonly MemoryBlock Block = default;

	internal AssemblyRefTableReader(int numberOfRows, int stringHeapRefSize, int blobHeapRefSize, MemoryBlock containingBlock, int containingBlockOffset, MetadataKind metadataKind)
	{
	}

	internal StringHandle GetName(int rowId)
	{
		return default;
	}
}
