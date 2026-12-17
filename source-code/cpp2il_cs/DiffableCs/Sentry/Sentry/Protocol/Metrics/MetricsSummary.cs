namespace Sentry.Protocol.Metrics;

[Nullable(0)]
[NullableContext(1)]
internal class MetricsSummary : ISentryJsonSerializable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<SpanMetric, String> <>9__2_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal string <WriteTo>b__2_0(SpanMetric x) { }

	}

	private readonly IDictionary<String, List`1<SpanMetric>> _measurements; //Field offset: 0x10

	public MetricsSummary(MetricsSummaryAggregator aggregator) { }

	public override void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger logger) { }

}

