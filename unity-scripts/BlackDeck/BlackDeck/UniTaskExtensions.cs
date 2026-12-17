using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Sentry;

namespace BlackDeck;

public static class UniTaskExtensions
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CTrackExecutionTime_003Ed__0<T> : IAsyncStateMachine where T : notnull
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<T> _003C_003Et__builder;

		public string stepName;

		public UniTask<T> task;

		public CancellationToken token;

		private float _003CstartTime_003E5__2;

		private ITransactionTracer _003Ctracer_003E5__3;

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
	private struct _003CTrackExecutionTime_003Ed__1 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public string stepName;

		public UniTask task;

		public CancellationToken token;

		private float _003CstartTime_003E5__2;

		private ITransactionTracer _003Ctracer_003E5__3;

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

	[AsyncStateMachine(typeof(_003CTrackExecutionTime_003Ed__0<>))]
	public static UniTask<T> TrackExecutionTime<T>(this UniTask<T> task, string stepName, CancellationToken token) where T : notnull
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CTrackExecutionTime_003Ed__1))]
	public static UniTask TrackExecutionTime(this UniTask task, string stepName, CancellationToken token)
	{
		return default;
	}
}
