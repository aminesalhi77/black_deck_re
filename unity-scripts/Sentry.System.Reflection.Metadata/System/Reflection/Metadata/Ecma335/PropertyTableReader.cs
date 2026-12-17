using System.Reflection.Internal;

namespace System.Reflection.Metadata.Ecma335;

internal readonly struct PropertyTableReader
{
	internal readonly int NumberOfRows = 0;

	private readonly bool _IsStringHeapRefSizeSmall = false;

	private readonly bool _IsBlobHeapRefSizeSmall = false;

	private readonly int _FlagsOffset = 0;

	private readonly int _NameOffset = 0;

	private readonly int _SignatureOffset = 0;

	internal readonly int RowSize = 0;

	internal readonly MemoryBlock Block = default;

	internal PropertyTableReader(int numberOfRows, int stringHeapRefSize, int blobHeapRefSize, MemoryBlock containingBlock, int containingBlockOffset)
	{
	}
}
