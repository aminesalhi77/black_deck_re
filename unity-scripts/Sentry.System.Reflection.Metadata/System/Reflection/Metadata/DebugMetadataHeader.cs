using System.Collections.Immutable;

namespace System.Reflection.Metadata;

internal sealed class DebugMetadataHeader
{
	private readonly ImmutableArray<byte> Id;

	private readonly MethodDefinitionHandle EntryPoint;

	private readonly int IdStartOffset;

	internal DebugMetadataHeader(ImmutableArray<byte> id, MethodDefinitionHandle entryPoint, int idStartOffset)
	{
	}
}
