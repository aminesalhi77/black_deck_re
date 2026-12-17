using System.Reflection.Internal;

namespace System.Reflection.Metadata.Ecma335;

internal struct TypeDefTableReader
{
	internal readonly int NumberOfRows = 0;

	private readonly bool _IsFieldRefSizeSmall = false;

	private readonly bool _IsMethodRefSizeSmall = false;

	private readonly bool _IsTypeDefOrRefRefSizeSmall = false;

	private readonly bool _IsStringHeapRefSizeSmall = false;

	private readonly int _FlagsOffset = 0;

	private readonly int _NameOffset = 0;

	private readonly int _NamespaceOffset = 0;

	private readonly int _ExtendsOffset = 0;

	private readonly int _FieldListOffset = 0;

	private readonly int _MethodListOffset = 0;

	internal readonly int RowSize = 0;

	internal MemoryBlock Block = default;

	internal TypeDefTableReader(int numberOfRows, int fieldRefSize, int methodRefSize, int typeDefOrRefRefSize, int stringHeapRefSize, MemoryBlock containingBlock, int containingBlockOffset)
	{
	}
}
