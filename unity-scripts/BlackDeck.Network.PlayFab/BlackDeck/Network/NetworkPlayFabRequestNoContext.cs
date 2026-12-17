using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace BlackDeck.Network;

internal abstract class NetworkPlayFabRequestNoContext<TResult> : NetworkRequestBase2<TResult> where TResult : notnull, INetworkResult, new()
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass0_0
	{
		public CancellationToken token;
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass0_1
	{
		public UniTaskCompletionSource<NetworkError> taskError;

		public _003C_003Ec__DisplayClass0_0 CS_0024_003C_003E8__locals1;

		internal void _003CSend_003Eb__0()
		{
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CSend_003Ed__0 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CancellationToken token;

		public NetworkPlayFabRequestNoContext<TResult> _003C_003E4__this;

		private _003C_003Ec__DisplayClass0_0 _003C_003E8__1;

		private _003C_003Ec__DisplayClass0_1 _003C_003E8__2;

		private UniTask<(int winArgumentIndex, TResult result1, NetworkError result2)>.Awaiter _003C_003Eu__1;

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

	[AsyncStateMachine(typeof(NetworkPlayFabRequestNoContext<>._003CSend_003Ed__0))]
	public override UniTask Send(CancellationToken token)
	{
		return default;
	}

	protected abstract void SendInternal(UniTaskCompletionSource<TResult> taskSourceSuccess, UniTaskCompletionSource<NetworkError> taskSourceError);
}
