namespace System.Collections.Immutable;

[Extension]
[Nullable(0)]
[NullableContext(1)]
internal static class ImmutableArray
{
	internal static readonly Byte[] TwoElementArray; //Field offset: 0x0

	private static ImmutableArray() { }

	public static Builder<T> CreateBuilder(int initialCapacity) { }

}

