using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using Sentry.Extensibility;

namespace Sentry;

public class Scope : IEventLike, IHasTags, IHasExtra
{
	[CompilerGenerated]
	private sealed class _003CGetAllEventProcessors_003Ed__114 : IEnumerable<ISentryEventProcessor>, IEnumerable, IEnumerator<ISentryEventProcessor>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private ISentryEventProcessor _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public Scope _003C_003E4__this;

		private IEnumerator<ISentryEventProcessor> _003C_003E7__wrap1;

		ISentryEventProcessor IEnumerator<ISentryEventProcessor>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CGetAllEventProcessors_003Ed__114(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		private void _003C_003Em__Finally1()
		{
		}

		private void _003C_003Em__Finally2()
		{
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}

		[DebuggerHidden]
		IEnumerator<ISentryEventProcessor> IEnumerable<ISentryEventProcessor>.GetEnumerator()
		{
			return null;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	[CompilerGenerated]
	private sealed class _003CGetAllExceptionProcessors_003Ed__116 : IEnumerable<ISentryEventExceptionProcessor>, IEnumerable, IEnumerator<ISentryEventExceptionProcessor>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private ISentryEventExceptionProcessor _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public Scope _003C_003E4__this;

		private IEnumerator<ISentryEventExceptionProcessor> _003C_003E7__wrap1;

		ISentryEventExceptionProcessor IEnumerator<ISentryEventExceptionProcessor>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CGetAllExceptionProcessors_003Ed__116(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		private void _003C_003Em__Finally1()
		{
		}

		private void _003C_003Em__Finally2()
		{
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}

		[DebuggerHidden]
		IEnumerator<ISentryEventExceptionProcessor> IEnumerable<ISentryEventExceptionProcessor>.GetEnumerator()
		{
			return null;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	[CompilerGenerated]
	private sealed class _003CGetAllTransactionProcessors_003Ed__115 : IEnumerable<ISentryTransactionProcessor>, IEnumerable, IEnumerator<ISentryTransactionProcessor>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private ISentryTransactionProcessor _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public Scope _003C_003E4__this;

		private IEnumerator<ISentryTransactionProcessor> _003C_003E7__wrap1;

		ISentryTransactionProcessor IEnumerator<ISentryTransactionProcessor>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CGetAllTransactionProcessors_003Ed__115(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		private void _003C_003Em__Finally1()
		{
		}

		private void _003C_003Em__Finally2()
		{
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}

		[DebuggerHidden]
		IEnumerator<ISentryTransactionProcessor> IEnumerable<ISentryTransactionProcessor>.GetEnumerator()
		{
			return null;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	private readonly object _lastEventIdSync;

	private SentryId _lastEventId;

	private readonly object _evaluationSync;

	private bool _hasEvaluated;

	private readonly Lazy<ConcurrentBag<ISentryEventExceptionProcessor>> _lazyExceptionProcessors;

	private readonly Lazy<ConcurrentBag<ISentryEventProcessor>> _lazyEventProcessors;

	private readonly Lazy<ConcurrentBag<ISentryTransactionProcessor>> _lazyTransactionProcessors;

	[CompilerGenerated]
	private EventHandler<Scope>? OnEvaluating;

	private SentryRequest? _request;

	private readonly SentryContexts _contexts;

	private SentryUser? _user;

	private string? _fallbackTransactionName;

	private readonly AsyncLocal<ITransactionTracer?> _transaction;

	private ConcurrentQueue<Breadcrumb> _breadcrumbs;

	private readonly ConcurrentDictionary<string, object?> _extra;

	private readonly ConcurrentDictionary<string, string> _tags;

	private ConcurrentBag<SentryAttachment> _attachments;

	private ISpan? _span;

	private readonly ReaderWriterLockSlim _transactionLock;

	internal SentryOptions Options { get; }

	internal bool Locked { get; }

	internal SentryId LastEventId
	{
		set
		{
		}
	}

	internal ConcurrentBag<ISentryEventExceptionProcessor> ExceptionProcessors => null;

	internal ConcurrentBag<ISentryEventProcessor> EventProcessors => null;

	internal ConcurrentBag<ISentryTransactionProcessor> TransactionProcessors => null;

	public SentryLevel? Level { get; set; }

	public SentryRequest Request => null;

	public SentryContexts Contexts => null;

	internal Action<SentryUser?> UserChanged => null;

	public SentryUser User
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public string? Release { get; set; }

	public string? Distribution { get; set; }

	public string? Environment { get; set; }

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

	public ITransactionTracer? Transaction
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	internal SentryPropagationContext PropagationContext { get; set; }

	internal SessionUpdate? SessionUpdate { get; set; }

	public SdkVersion Sdk { get; }

	public IReadOnlyList<string> Fingerprint { get; set; }

	public IReadOnlyCollection<Breadcrumb> Breadcrumbs => null;

	public IReadOnlyDictionary<string, object?> Extra => null;

	public IReadOnlyDictionary<string, string> Tags => null;

	public IReadOnlyCollection<SentryAttachment> Attachments => null;

	public ISpan? Span => null;

	public Scope(SentryOptions? options)
	{
	}

	internal Scope(SentryOptions? options, SentryPropagationContext? propagationContext)
	{
	}

	public void AddBreadcrumb(Breadcrumb breadcrumb)
	{
	}

	public void AddBreadcrumb(Breadcrumb breadcrumb, SentryHint hint)
	{
	}

	public void SetExtra(string key, object? value)
	{
	}

	public void SetTag(string key, string value)
	{
	}

	public void AddAttachment(SentryAttachment attachment)
	{
	}

	public void Apply(IEventLike other)
	{
	}

	public void Apply(Scope other)
	{
	}

	public void Apply(object state)
	{
	}

	public Scope Clone()
	{
		return null;
	}

	internal void Evaluate()
	{
	}

	[IteratorStateMachine(typeof(_003CGetAllEventProcessors_003Ed__114))]
	public IEnumerable<ISentryEventProcessor> GetAllEventProcessors()
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CGetAllTransactionProcessors_003Ed__115))]
	public IEnumerable<ISentryTransactionProcessor> GetAllTransactionProcessors()
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CGetAllExceptionProcessors_003Ed__116))]
	public IEnumerable<ISentryEventExceptionProcessor> GetAllExceptionProcessors()
	{
		return null;
	}

	internal void ResetTransaction(ITransactionTracer? expectedCurrentTransaction)
	{
	}
}
