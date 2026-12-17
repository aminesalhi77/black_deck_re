using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Sentry.Internal;
using Sentry.Protocol.Metrics;

namespace Sentry;

internal static class MetricHelper
{
	private static readonly RandomValuesFactory Random;

	private static readonly DateTimeOffset UnixEpoch;

	private static readonly Regex InvalidMetricKeyOrNameCharacters;

	private static readonly Regex InvalidTagKeyCharacters;

	private static readonly Regex InvalidMetricUnitCharacters;

	internal static double FlushShift;

	private static readonly Lazy<KeyValuePair<string, string>[]> LazyTagValueReplacements;

	public static string GetMetricBucketKey(MetricType type, string metricKey, MeasurementUnit unit, IDictionary<string, string>? tags)
	{
		return null;
	}

	internal static string GetTagsKey(IDictionary<string, string>? tags)
	{
		return null;
	}
}
