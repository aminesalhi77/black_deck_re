namespace Sentry;

[Extension]
[Nullable(0)]
[NullableContext(1)]
internal static class MetricHelper
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal KeyValuePair<String, String>[] <.cctor>b__22_0() { }

	}

	private static readonly RandomValuesFactory Random; //Field offset: 0x0
	private static readonly DateTimeOffset UnixEpoch; //Field offset: 0x8
	private static readonly Regex InvalidMetricKeyOrNameCharacters; //Field offset: 0x18
	private static readonly Regex InvalidTagKeyCharacters; //Field offset: 0x20
	private static readonly Regex InvalidMetricUnitCharacters; //Field offset: 0x28
	internal static double FlushShift; //Field offset: 0x30
	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 0, 1, 1})]
	private static readonly Lazy<KeyValuePair`2<String, String>[]> LazyTagValueReplacements; //Field offset: 0x38

	private static MetricHelper() { }

	[CompilerGenerated]
	internal static string <GetTagsKey>g__EscapeString|21_0(string input, Char[] charsToEscape) { }

	public static string GetMetricBucketKey(MetricType type, string metricKey, MeasurementUnit unit, IDictionary<String, String> tags) { }

	internal static string GetTagsKey(IDictionary<String, String> tags) { }

}

