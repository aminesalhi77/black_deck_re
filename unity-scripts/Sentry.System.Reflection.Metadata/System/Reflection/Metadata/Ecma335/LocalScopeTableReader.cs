using System.Reflection.Internal;

namespace System.Reflection.Metadata.Ecma335;

internal readonly struct LocalScopeTableReader
{
	internal readonly int NumberOfRows = 0;

	private readonly bool _isMethodRefSmall = false;

	private readonly bool _isImportScopeRefSmall = false;

	private readonly bool _isLocalConstantRefSmall = false;

	private readonly bool _isLocalVariableRefSmall = false;

	private readonly int _importScopeOffset = 0;

	private readonly int _variableListOffset = 0;

	private readonly int _constantListOffset = 0;

	private readonly int _startOffsetOffset = 0;

	private readonly int _lengthOffset = 0;

	internal readonly int RowSize = 0;

	internal readonly MemoryBlock Block = default;

	internal LocalScopeTableReader(int numberOfRows, bool declaredSorted, int methodRefSize, int importScopeRefSize, int localVariableRefSize, int localConstantRefSize, MemoryBlock containingBlock, int containingBlockOffset)
	{
	}
}
