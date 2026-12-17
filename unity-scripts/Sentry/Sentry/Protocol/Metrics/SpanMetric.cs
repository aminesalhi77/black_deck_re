using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Sentry.Extensibility;

namespace Sentry.Protocol.Metrics;

internal class SpanMetric : IEquatable<SpanMetric>
{
	[CompilerGenerated]
	protected virtual Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return null;
		}
	}

	public MetricType MetricType { get; }

	public string Key { get; }

	public MeasurementUnit Unit { get; }

	public IDictionary<string, string>? Tags { get; }

	public double Min { get; }

	public double Max { get; }

	public double Sum { get; }

	public double Count { get; }

	public string ExportKey => null;

	public void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger? logger)
	{
	}

	[CompilerGenerated]
	public virtual bool Equals(SpanMetric? other)
	{
		return false;
	}
}
