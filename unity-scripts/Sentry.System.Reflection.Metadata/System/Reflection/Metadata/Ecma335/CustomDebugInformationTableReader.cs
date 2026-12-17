using System.Reflection.Internal;

namespace System.Reflection.Metadata.Ecma335;

internal readonly struct CustomDebugInformationTableReader
{
	internal readonly int NumberOfRows = 0;

	private readonly bool _isHasCustomDebugInformationRefSizeSmall = false;

	private readonly bool _isGuidHeapRefSizeSmall = false;

	private readonly bool _isBlobHeapRefSizeSmall = false;

	private readonly int _kindOffset = 0;

	private readonly int _valueOffset = 0;

	internal readonly int RowSize = 0;

	internal readonly MemoryBlock Block = default;

	internal CustomDebugInformationTableReader(int numberOfRows, bool declaredSorted, int hasCustomDebugInformationRefSize, int guidHeapRefSize, int blobHeapRefSize, MemoryBlock containingBlock, int containingBlockOffset)
	{
	}
}
