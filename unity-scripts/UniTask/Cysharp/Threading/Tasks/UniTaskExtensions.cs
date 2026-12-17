using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Threading.Tasks.Sources;
using Cysharp.Threading.Tasks.CompilerServices;

namespace Cysharp.Threading.Tasks;

public static class UniTaskExtensions
{
	private sealed class AttachExternalCancellationSource : IUniTaskSource, IValueTaskSource
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CRunTask_003Ed__5 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

			public UniTask task;

			public AttachExternalCancellationSource _003C_003E4__this;

			private UniTask.Awaiter _003C_003Eu__1;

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

		private static readonly Action<object> cancellationCallbackDelegate;

		private CancellationToken cancellationToken;

		private CancellationTokenRegistration tokenRegistration;

		private UniTaskCompletionSourceCore<AsyncUnit> core;

		public AttachExternalCancellationSource(UniTask task, CancellationToken cancellationToken)
		{
		}

		[AsyncStateMachine(typeof(_003CRunTask_003Ed__5))]
		private UniTaskVoid RunTask(UniTask task)
		{
			return default;
		}

		private static void CancellationCallback(object state)
		{
		}

		public void GetResult(short token)
		{
		}

		public UniTaskStatus GetStatus(short token)
		{
			return UniTaskStatus.Pending;
		}

		public void OnCompleted(Action<object> continuation, object state, short token)
		{
		}

		public UniTaskStatus UnsafeGetStatus()
		{
			return UniTaskStatus.Pending;
		}
	}

	private sealed class AttachExternalCancellationSource<T> : IUniTaskSource<T>, IUniTaskSource, IValueTaskSource, IValueTaskSource<T> where T : notnull
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CRunTask_003Ed__5 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

			public UniTask<T> task;

			public AttachExternalCancellationSource<T> _003C_003E4__this;

			private UniTask<T>.Awaiter _003C_003Eu__1;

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

		private static readonly Action<object> cancellationCallbackDelegate;

		private CancellationToken cancellationToken;

		private CancellationTokenRegistration tokenRegistration;

		private UniTaskCompletionSourceCore<T> core;

		public AttachExternalCancellationSource(UniTask<T> task, CancellationToken cancellationToken)
		{
		}

		[AsyncStateMachine(typeof(AttachExternalCancellationSource<>._003CRunTask_003Ed__5))]
		private UniTaskVoid RunTask(UniTask<T> task)
		{
			return default;
		}

		private static void CancellationCallback(object state)
		{
		}

		void IUniTaskSource.GetResult(short token)
		{
		}

		public T GetResult(short token)
		{
			return default;
		}

		public UniTaskStatus GetStatus(short token)
		{
			return UniTaskStatus.Pending;
		}

		public void OnCompleted(Action<object> continuation, object state, short token)
		{
		}

		public UniTaskStatus UnsafeGetStatus()
		{
			return UniTaskStatus.Pending;
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CContinueWith_003Ed__22<T> : IAsyncStateMachine where T : notnull
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public Action<T> continuationFunction;

		public UniTask<T> task;

		private Action<T> _003C_003E7__wrap1;

		private UniTask<T>.Awaiter _003C_003Eu__1;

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
	private struct _003CContinueWith_003Ed__23<T> : IAsyncStateMachine where T : notnull
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public Func<T, UniTask> continuationFunction;

		public UniTask<T> task;

		private Func<T, UniTask> _003C_003E7__wrap1;

		private UniTask<T>.Awaiter _003C_003Eu__1;

		private UniTask.Awaiter _003C_003Eu__2;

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
	private struct _003CContinueWith_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UniTask task;

		public Action continuationFunction;

		private UniTask.Awaiter _003C_003Eu__1;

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
	private struct _003CTimeoutWithoutException_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public TimeSpan timeout;

		public DelayType delayType;

		public PlayerLoopTiming timeoutCheckTiming;

		public UniTask task;

		public CancellationTokenSource taskCancellationTokenSource;

		private CancellationTokenSource _003CdelayCancellationTokenSource_003E5__2;

		private UniTask<(int winArgumentIndex, bool result1, bool result2)>.Awaiter _003C_003Eu__1;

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

	public static UniTask<T> AsUniTask<T>(this Task<T> task, bool useCurrentSynchronizationContext = true) where T : notnull
	{
		return default;
	}

	public static UniTask AsUniTask(this Task task, bool useCurrentSynchronizationContext = true)
	{
		return default;
	}

	public static Task<T> AsTask<T>(this UniTask<T> task) where T : notnull
	{
		return null;
	}

	public static UniTask AttachExternalCancellation(this UniTask task, CancellationToken cancellationToken)
	{
		return default;
	}

	public static UniTask<T?> AttachExternalCancellation<T>(this UniTask<T> task, CancellationToken cancellationToken)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CTimeoutWithoutException_003Ed__14))]
	public static UniTask<bool> TimeoutWithoutException(this UniTask task, TimeSpan timeout, DelayType delayType = DelayType.DeltaTime, PlayerLoopTiming timeoutCheckTiming = PlayerLoopTiming.Update, CancellationTokenSource taskCancellationTokenSource = null)
	{
		return default;
	}

	public static void Forget(this UniTask task)
	{
	}

	public static void Forget<T>(this UniTask<T> task)
	{
	}

	[AsyncStateMachine(typeof(_003CContinueWith_003Ed__22<>))]
	public static UniTask ContinueWith<T>(this UniTask<T> task, Action<T> continuationFunction) where T : notnull
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CContinueWith_003Ed__23<>))]
	public static UniTask ContinueWith<T>(this UniTask<T> task, Func<T, UniTask> continuationFunction) where T : notnull
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CContinueWith_003Ed__26))]
	public static UniTask ContinueWith(this UniTask task, Action continuationFunction)
	{
		return default;
	}
}
