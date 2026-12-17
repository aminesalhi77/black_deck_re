using System.Reflection.Internal;

namespace System.Reflection.Metadata.Ecma335;

internal readonly struct ManifestResourceTableReader
{
	internal readonly int NumberOfRows = 0;

	private readonly bool _IsImplementationRefSizeSmall = false;

	private readonly bool _IsStringHeapRefSizeSmall = false;

	private readonly int _OffsetOffset = 0;

	private readonly int _FlagsOffset = 0;

	private readonly int _NameOffset = 0;

	private readonly int _ImplementationOffset = 0;

	internal readonly int RowSize = 0;

	internal readonly MemoryBlock Block = default;

	internal ManifestResourceTableReader(int numberOfRows, int implementationRefSize, int stringHeapRefSize, MemoryBlock containingBlock, int containingBlockOffset)
	{
	}
}
