using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace System.Diagnostics;

public class DiagnosticListener : DiagnosticSource, IDisposable
{
	private sealed class DiagnosticSubscription : IDisposable
	{
		internal IObserver<KeyValuePair<string, object>> Observer;

		internal Predicate<string> IsEnabled1Arg;

		internal Func<string, object, object, bool> IsEnabled3Arg;

		internal DiagnosticListener Owner;

		internal DiagnosticSubscription Next;

		public void Dispose()
		{
		}

		private static DiagnosticSubscription Remove(DiagnosticSubscription subscriptions, DiagnosticSubscription subscription)
		{
			return null;
		}
	}

	private sealed class AllListenerObservable
	{
		internal sealed class AllListenerSubscription
		{
			internal readonly IObserver<DiagnosticListener> Subscriber;

			internal AllListenerSubscription Next;
		}

		private AllListenerSubscription _subscriptions;

		internal void OnNewDiagnosticListener(DiagnosticListener diagnosticListener)
		{
		}
	}

	private DiagnosticSubscription _subscriptions;

	private DiagnosticListener _next;

	private bool _disposed;

	private static DiagnosticListener s_allListeners;

	private static AllListenerObservable s_allListenerObservable;

	private static readonly object s_allListenersLock;

	public string Name { get; private set; }

	public DiagnosticListener(string name)
	{
	}

	public virtual void Dispose()
	{
	}

	public override string ToString()
	{
		return null;
	}

	public bool IsEnabled()
	{
		return false;
	}

	public override bool IsEnabled(string name)
	{
		return false;
	}

	public override bool IsEnabled(string name, object? arg1, object? arg2 = null)
	{
		return false;
	}

	[RequiresUnreferencedCode("The type of object being written to DiagnosticSource cannot be discovered statically.")]
	public override void Write(string name, object? value)
	{
	}
}
