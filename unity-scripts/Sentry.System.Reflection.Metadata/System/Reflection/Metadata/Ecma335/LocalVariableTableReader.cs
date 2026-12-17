using System.Reflection.Internal;

namespace System.Reflection.Metadata.Ecma335;

internal readonly struct LocalVariableTableReader
{
	internal readonly int NumberOfRows = 0;

	private readonly bool _isStringHeapRefSizeSmall = false;

	private readonly int _attributesOffset = 0;

	private readonly int _indexOffset = 0;

	private readonly int _nameOffset = 0;

	internal readonly int RowSize = 0;

	internal readonly MemoryBlock Block = default;

	internal LocalVariableTableReader(int numberOfRows, int stringHeapRefSize, MemoryBlock containingBlock, int containingBlockOffset)
	{
	}
}
