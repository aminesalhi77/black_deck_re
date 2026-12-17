using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using System.Threading.Tasks.Sources;

namespace BlackDeck;

public static class TaskExtensions
{
	[CompilerGenerated]
	private sealed class _003CWhenEach_003Ed__2<T> : IAsyncEnumerable<WhenEachResult<T>>, IAsyncEnumerator<WhenEachResult<T>>, IAsyncDisposable, IValueTaskSource<bool>, IValueTaskSource, IAsyncStateMachine where T : notnull
	{
		public int _003C_003E1__state;

		public AsyncIteratorMethodBuilder _003C_003Et__builder;

		public ManualResetValueTaskSourceCore<bool> _003C_003Ev__promiseOfValueOrEnd;

		private WhenEachResult<T> _003C_003E2__current;

		private bool _003C_003Ew__disposeMode;

		private CancellationTokenSource _003C_003Ex__combinedTokens;

		private int _003C_003El__initialThreadId;

		private IEnumerable<Task<T>> tasks;

		public IEnumerable<Task<T>> _003C_003E3__tasks;

		private CancellationToken cancellationToken;

		public CancellationToken _003C_003E3__cancellationToken;

		private List<Task<T>> _003Cpending_003E5__2;

		private ConfiguredTaskAwaitable<Task<T>>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private ConfiguredTaskAwaitable<T>.ConfiguredTaskAwaiter _003C_003Eu__2;

		WhenEachResult<T> IAsyncEnumerator<WhenEachResult<T>>.Current
		{
			[DebuggerHidden]
			get
			{
				return default;
			}
		}

		[DebuggerHidden]
		public _003CWhenEach_003Ed__2(int _003C_003E1__state)
		{
		}

		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}

		[DebuggerHidden]
		IAsyncEnumerator<WhenEachResult<T>> IAsyncEnumerable<WhenEachResult<T>>.GetAsyncEnumerator(CancellationToken cancellationToken)
		{
			return null;
		}

		[DebuggerHidden]
		ValueTask<bool> IAsyncEnumerator<WhenEachResult<T>>.MoveNextAsync()
		{
			return default;
		}

		[DebuggerHidden]
		bool IValueTaskSource<bool>.GetResult(short token)
		{
			return false;
		}

		[DebuggerHidden]
		ValueTaskSourceStatus IValueTaskSource<bool>.GetStatus(short token)
		{
			return ValueTaskSourceStatus.Pending;
		}

		[DebuggerHidden]
		void IValueTaskSource<bool>.OnCompleted(Action<object> continuation, object state, short token, ValueTaskSourceOnCompletedFlags flags)
		{
		}

		[DebuggerHidden]
		void IValueTaskSource.GetResult(short token)
		{
		}

		[DebuggerHidden]
		ValueTaskSourceStatus IValueTaskSource.GetStatus(short token)
		{
			return ValueTaskSourceStatus.Pending;
		}

		[DebuggerHidden]
		void IValueTaskSource.OnCompleted(Action<object> continuation, object state, short token, ValueTaskSourceOnCompletedFlags flags)
		{
		}

		[DebuggerHidden]
		ValueTask IAsyncDisposable.DisposeAsync()
		{
			return default;
		}
	}

	public static void Forget(this Task task)
	{
	}

	public static IAsyncEnumerable<WhenEachResult<T>> WhenEach<T>(params Task<T>[] tasks) where T : notnull
	{
		return null;
	}

	[AsyncIteratorStateMachine(typeof(_003CWhenEach_003Ed__2<>))]
	public static IAsyncEnumerable<WhenEachResult<T>> WhenEach<T>(IEnumerable<Task<T>> tasks, [EnumeratorCancellation] CancellationToken cancellationToken = default(CancellationToken)) where T : notnull
	{
		return null;
	}
}
