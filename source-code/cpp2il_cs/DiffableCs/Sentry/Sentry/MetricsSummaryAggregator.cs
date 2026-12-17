namespace Sentry;

[Nullable(0)]
[NullableContext(1)]
internal class MetricsSummaryAggregator
{
	[CompilerGenerated]
	private readonly Lazy<ConcurrentDictionary`2<String, SpanMetric>> <LazyMeasurements>k__BackingField; //Field offset: 0x10

	private Lazy<ConcurrentDictionary`2<String, SpanMetric>> LazyMeasurements
	{
		[CompilerGenerated]
		private get { } //Length: 8
	}

	internal ConcurrentDictionary<String, SpanMetric> Measurements
	{
		internal get { } //Length: 80
	}

	[CompilerGenerated]
	private Lazy<ConcurrentDictionary`2<String, SpanMetric>> get_LazyMeasurements() { }

	internal ConcurrentDictionary<String, SpanMetric> get_Measurements() { }

}

