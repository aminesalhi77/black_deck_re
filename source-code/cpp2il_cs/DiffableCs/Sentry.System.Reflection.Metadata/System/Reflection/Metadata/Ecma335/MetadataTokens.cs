namespace System.Reflection.Metadata.Ecma335;

[Extension]
[Nullable(0)]
[NullableContext(1)]
internal static class MetadataTokens
{
	public static readonly int TableCount; //Field offset: 0x0
	public static readonly int HeapCount; //Field offset: 0x4

	private static MetadataTokens() { }

	public static Handle Handle(int token) { }

}

