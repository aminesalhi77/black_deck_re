using System.Diagnostics.CodeAnalysis;

namespace System.Diagnostics;

public readonly struct ActivityContext(ActivityTraceId traceId, ActivitySpanId spanId, ActivityTraceFlags traceFlags, string? traceState = null, bool isRemote = false) : IEquatable<ActivityContext>
{
	public ActivityTraceId TraceId { get; } = default;

	public ActivitySpanId SpanId { get; } = default;

	public ActivityTraceFlags TraceFlags { get; } = ActivityTraceFlags.None;

	public string? TraceState { get; } = null;

	public bool IsRemote { get; } = false;

	public static bool TryParse(string? traceParent, string? traceState, out ActivityContext context)
	{
		context = default;
		return false;
	}

	public bool Equals(ActivityContext value)
	{
		return false;
	}

	public override bool Equals([NotNullWhen(true)] object? obj)
	{
		return false;
	}

	public static bool operator ==(ActivityContext left, ActivityContext right)
	{
		return false;
	}

	public static bool operator !=(ActivityContext left, ActivityContext right)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}
}
