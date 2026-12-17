using System.Reflection.Internal;

namespace System.Reflection.Metadata.Ecma335;

internal readonly struct DeclSecurityTableReader
{
	internal readonly int NumberOfRows = 0;

	private readonly bool _IsHasDeclSecurityRefSizeSmall = false;

	private readonly bool _IsBlobHeapRefSizeSmall = false;

	private readonly int _ActionOffset = 0;

	private readonly int _ParentOffset = 0;

	private readonly int _PermissionSetOffset = 0;

	internal readonly int RowSize = 0;

	internal readonly MemoryBlock Block = default;

	internal DeclSecurityTableReader(int numberOfRows, bool declaredSorted, int hasDeclSecurityRefSize, int blobHeapRefSize, MemoryBlock containingBlock, int containingBlockOffset)
	{
	}

	private bool CheckSorted()
	{
		return false;
	}
}
