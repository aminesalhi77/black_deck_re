using System.Reflection.Internal;

namespace System.Reflection.Metadata.Ecma335;

internal readonly struct StateMachineMethodTableReader
{
	internal readonly int NumberOfRows = 0;

	private readonly bool _isMethodRefSizeSmall = false;

	private readonly int _kickoffMethodOffset = 0;

	internal readonly int RowSize = 0;

	internal readonly MemoryBlock Block = default;

	internal StateMachineMethodTableReader(int numberOfRows, bool declaredSorted, int methodRefSize, MemoryBlock containingBlock, int containingBlockOffset)
	{
	}
}
