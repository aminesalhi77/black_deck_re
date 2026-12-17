namespace Sentry.Protocol.Metrics;

[Extension]
internal static class MetricTypeExtensions
{

	[Extension]
	[NullableContext(1)]
	internal static string ToStatsdType(MetricType type) { }

}

