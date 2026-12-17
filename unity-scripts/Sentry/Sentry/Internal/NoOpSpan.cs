using System;
using System.Collections.Generic;
using Sentry.Protocol;

namespace Sentry.Internal;

internal class NoOpSpan : ISpan, ISpanData, ITraceContext, IHasData, IHasTags, IHasExtra
{
	private static readonly ISpan Instance;

	public SpanId SpanId => default;

	public SpanId? ParentSpanId => null;

	public SentryId TraceId => default;

	public bool? IsSampled => null;

	public IReadOnlyDictionary<string, string> Tags => null;

	public IReadOnlyDictionary<string, object?> Extra => null;

	public IReadOnlyDictionary<string, object?> Data => null;

	public DateTimeOffset StartTimestamp => default;

	public DateTimeOffset? EndTimestamp => null;

	public bool IsFinished => false;

	public string Operation => null;

	public string? Description
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public SpanStatus? Status => null;

	public IReadOnlyDictionary<string, Measurement> Measurements => null;

	protected NoOpSpan()
	{
	}

	public ISpan StartChild(string operation)
	{
		return null;
	}

	public void Finish()
	{
	}

	public void Finish(SpanStatus status)
	{
	}

	public void SetTag(string key, string value)
	{
	}

	public void SetExtra(string key, object? value)
	{
	}
}
