using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace Nakama;

internal class RetryInvoker
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CInvokeWithRetry_003Ed__2<T> : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<T> _003C_003Et__builder;

		public Func<Task<T>> request;

		public RetryHistory history;

		public RetryInvoker _003C_003E4__this;

		private TaskAwaiter<T> _003C_003Eu__1;

		private TaskAwaiter _003C_003Eu__2;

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
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CInvokeWithRetry_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public Func<Task> request;

		public RetryHistory history;

		public RetryInvoker _003C_003E4__this;

		private object _003C_003E7__wrap1;

		private int _003C_003E7__wrap2;

		private TaskAwaiter _003C_003Eu__1;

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
	}

	private readonly TransientExceptionDelegate _del;

	public RetryInvoker(TransientExceptionDelegate del)
	{
	}

	[AsyncStateMachine(typeof(_003CInvokeWithRetry_003Ed__2<>))]
	public Task<T> InvokeWithRetry<T>(Func<Task<T>> request, RetryHistory history)
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CInvokeWithRetry_003Ed__3))]
	public Task InvokeWithRetry(Func<Task> request, RetryHistory history)
	{
		return null;
	}

	private Retry CreateNewRetry(RetryHistory history)
	{
		return null;
	}

	private Task Backoff(RetryHistory history, Exception e)
	{
		return null;
	}
}
