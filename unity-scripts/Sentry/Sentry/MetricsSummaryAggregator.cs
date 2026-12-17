using System;
using System.Collections.Concurrent;
using Sentry.Protocol.Metrics;

namespace Sentry;

internal class MetricsSummaryAggregator
{
	private Lazy<ConcurrentDictionary<string, SpanMetric>> LazyMeasurements { get; }

	internal ConcurrentDictionary<string, SpanMetric> Measurements => null;
}
