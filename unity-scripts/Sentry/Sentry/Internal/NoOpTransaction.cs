using System.Collections.Generic;
using Sentry.Protocol;

namespace Sentry.Internal;

internal class NoOpTransaction : NoOpSpan, ITransactionTracer, ITransactionData, ISpanData, ITraceContext, IHasData, IHasTags, IHasExtra, ITransactionContext, IEventLike, ISpan
{
	public static ITransactionTracer Instance { get; }

	public SdkVersion Sdk => null;

	public string Name
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public TransactionNameSource NameSource => TransactionNameSource.Custom;

	public string? Distribution
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public SentryLevel? Level
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public SentryRequest Request => null;

	public SentryContexts Contexts => null;

	public SentryUser User => null;

	public string? Platform => null;

	public string? Release
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public string? Environment
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public string? TransactionName
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public IReadOnlyList<string> Fingerprint
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public IReadOnlyCollection<ISpan> Spans => null;

	public IReadOnlyCollection<Breadcrumb> Breadcrumbs => null;

	private NoOpTransaction()
	{
	}

	public ISpan? GetLastActiveSpan()
	{
		return null;
	}

	public void AddBreadcrumb(Breadcrumb breadcrumb)
	{
	}
}
