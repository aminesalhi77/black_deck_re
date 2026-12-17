//Type is in global namespace

[DebuggerNonUserCode]
[EditorBrowsable(EditorBrowsableState::Never (1))]
[ExcludeFromCodeCoverage]
[Extension]
[Nullable(0)]
[NullableContext(1)]
internal static class PolyfillExtensions
{
	private static ConcurrentDictionary<ParameterInfo, NullabilityInfo> parameterCache; //Field offset: 0x0
	private static ConcurrentDictionary<PropertyInfo, NullabilityInfo> propertyCache; //Field offset: 0x8
	private static ConcurrentDictionary<EventInfo, NullabilityInfo> eventCache; //Field offset: 0x10
	private static ConcurrentDictionary<FieldInfo, NullabilityInfo> fieldCache; //Field offset: 0x18

	private static PolyfillExtensions() { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.string.contains#system-string-contains(system-string-system-stringcomparison)")]
	[Extension]
	public static bool Contains(string target, string value, StringComparison comparisonType) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.string.contains#system-string-contains(system-char)")]
	[Extension]
	public static bool Contains(string target, char value) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.io.stream.copytoasync#system-io-stream-copytoasync(system-io-stream-system-threading-cancellationtoken)")]
	[Extension]
	public static Task CopyToAsync(Stream target, Stream destination, CancellationToken cancellationToken = null) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.keyvaluepair-2.deconstruct")]
	[Extension]
	public static void Deconstruct(KeyValuePair<TKey, TValue> target, out TKey key, out TValue value) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.collectionextensions.getvalueordefault")]
	[Extension]
	[NullableContext(2)]
	public static TValue GetValueOrDefault(IReadOnlyDictionary<TKey, TValue> target, TKey key) { }

	[Extension]
	public static Stream ReadAsStream(HttpContent content, CancellationToken cancellationToken = null) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpcontent.readasstreamasync#system-net-http-httpcontent-readasstreamasync(system-threading-cancellationtoken)")]
	[Extension]
	public static Task<Stream> ReadAsStreamAsync(HttpContent httpContent, CancellationToken cancellationToken = null) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpcontent.readasstringasync#system-net-http-httpcontent-readasstringasync(system-threading-cancellationtoken)")]
	[Extension]
	public static Task<String> ReadAsStringAsync(HttpContent httpContent, CancellationToken cancellationToken = null) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.linq.enumerable.skiplast")]
	[Extension]
	public static IEnumerable<TSource> SkipLast(IEnumerable<TSource> source, int count) { }

}

