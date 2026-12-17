using System.Reflection.Internal;

namespace System.Reflection.Metadata.Ecma335;

internal readonly struct ConstantTableReader
{
	internal readonly int NumberOfRows = 0;

	private readonly bool _IsHasConstantRefSizeSmall = false;

	private readonly bool _IsBlobHeapRefSizeSmall = false;

	private readonly int _TypeOffset = 0;

	private readonly int _ParentOffset = 0;

	private readonly int _ValueOffset = 0;

	internal readonly int RowSize = 0;

	internal readonly MemoryBlock Block = default;

	internal ConstantTableReader(int numberOfRows, bool declaredSorted, int hasConstantRefSize, int blobHeapRefSize, MemoryBlock containingBlock, int containingBlockOffset)
	{
	}

	private bool CheckSorted()
	{
		return false;
	}
}
