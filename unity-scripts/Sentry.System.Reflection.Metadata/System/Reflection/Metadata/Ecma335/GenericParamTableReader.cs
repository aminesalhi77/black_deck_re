using System.Reflection.Internal;

namespace System.Reflection.Metadata.Ecma335;

internal readonly struct GenericParamTableReader
{
	internal readonly int NumberOfRows = 0;

	private readonly bool _IsTypeOrMethodDefRefSizeSmall = false;

	private readonly bool _IsStringHeapRefSizeSmall = false;

	private readonly int _NumberOffset = 0;

	private readonly int _FlagsOffset = 0;

	private readonly int _OwnerOffset = 0;

	private readonly int _NameOffset = 0;

	internal readonly int RowSize = 0;

	internal readonly MemoryBlock Block = default;

	internal GenericParamTableReader(int numberOfRows, bool declaredSorted, int typeOrMethodDefRefSize, int stringHeapRefSize, MemoryBlock containingBlock, int containingBlockOffset)
	{
	}

	private bool CheckSorted()
	{
		return false;
	}
}
