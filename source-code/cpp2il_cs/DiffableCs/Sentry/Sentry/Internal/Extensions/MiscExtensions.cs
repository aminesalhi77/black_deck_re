namespace Sentry.Internal.Extensions;

[Extension]
[Nullable(0)]
[NullableContext(1)]
internal static class MiscExtensions
{
	private static readonly TimeSpan MaxTimeout; //Field offset: 0x0

	private static MiscExtensions() { }

	[Extension]
	public static void Add(ICollection<KeyValuePair`2<TKey, TValue>> collection, TKey key, TValue value) { }

	[Extension]
	public static void CancelAfterSafe(CancellationTokenSource cts, TimeSpan timeout) { }

	[Extension]
	internal static string GetRawMessage(AggregateException exception) { }

	[Extension]
	[NullableContext(2)]
	public static bool IsNull(object o) { }

	[Extension]
	[NullableContext(0)]
	public static Nullable<T> NullIfDefault(T value) { }

	[Extension]
	public static TOut Pipe(TIn input, Func<TIn, TOut> pipe) { }

	[Extension]
	public static string ToHexString(long l, bool upperCase = false) { }

	[Extension]
	public static string ToHexString(Byte[] bytes, bool upperCase = false) { }

	[Extension]
	[NullableContext(0)]
	public static string ToHexString(ReadOnlySpan<Byte> bytes, bool upperCase = false) { }

}

