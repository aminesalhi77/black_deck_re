using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Net.Http;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;

[EditorBrowsable(EditorBrowsableState.Never)]
[DebuggerNonUserCode]
[ExcludeFromCodeCoverage]
internal static class PolyfillExtensions
{
	private static ConcurrentDictionary<ParameterInfo, NullabilityInfo> parameterCache;

	private static ConcurrentDictionary<PropertyInfo, NullabilityInfo> propertyCache;

	private static ConcurrentDictionary<EventInfo, NullabilityInfo> eventCache;

	private static ConcurrentDictionary<FieldInfo, NullabilityInfo> fieldCache;

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpcontent.readasstreamasync#system-net-http-httpcontent-readasstreamasync(system-threading-cancellationtoken)")]
	public static Task<Stream> ReadAsStreamAsync(this HttpContent httpContent, CancellationToken cancellationToken = default(CancellationToken))
	{
		return null;
	}

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpcontent.readasstringasync#system-net-http-httpcontent-readasstringasync(system-threading-cancellationtoken)")]
	public static Task<string> ReadAsStringAsync(this HttpContent httpContent, CancellationToken cancellationToken = default(CancellationToken))
	{
		return null;
	}

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.linq.enumerable.skiplast")]
	public static IEnumerable<TSource> SkipLast<TSource>(this IEnumerable<TSource> source, int count) where TSource : notnull
	{
		return null;
	}

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.collectionextensions.getvalueordefault")]
	public static TValue? GetValueOrDefault<TKey, TValue>(this IReadOnlyDictionary<TKey, TValue> target, TKey key)
	{
		return default;
	}

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.keyvaluepair-2.deconstruct")]
	public static void Deconstruct<TKey, TValue>(this KeyValuePair<TKey, TValue> target, out TKey key, out TValue value) where TKey : notnull where TValue : notnull
	{
		key = default;
		value = default;
	}

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.io.stream.copytoasync#system-io-stream-copytoasync(system-io-stream-system-threading-cancellationtoken)")]
	public static Task CopyToAsync(this Stream target, Stream destination, CancellationToken cancellationToken = default(CancellationToken))
	{
		return null;
	}

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.string.contains#system-string-contains(system-string-system-stringcomparison)")]
	public static bool Contains(this string target, string value, StringComparison comparisonType)
	{
		return false;
	}

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.string.contains#system-string-contains(system-char)")]
	public static bool Contains(this string target, char value)
	{
		return false;
	}

	public static Stream ReadAsStream(this HttpContent content, CancellationToken cancellationToken = default(CancellationToken))
	{
		return null;
	}
}
