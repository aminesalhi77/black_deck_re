using System.Reflection.Internal;

namespace System.Reflection.Metadata.Ecma335;

internal readonly struct LocalConstantTableReader
{
	internal readonly int NumberOfRows = 0;

	private readonly bool _isStringHeapRefSizeSmall = false;

	private readonly bool _isBlobHeapRefSizeSmall = false;

	private readonly int _signatureOffset = 0;

	internal readonly int RowSize = 0;

	internal readonly MemoryBlock Block = default;

	internal LocalConstantTableReader(int numberOfRows, int stringHeapRefSize, int blobHeapRefSize, MemoryBlock containingBlock, int containingBlockOffset)
	{
	}
}
