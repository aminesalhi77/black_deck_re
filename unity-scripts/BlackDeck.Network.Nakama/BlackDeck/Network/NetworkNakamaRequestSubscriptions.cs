using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Nakama;

namespace BlackDeck.Network;

internal sealed class NetworkNakamaRequestSubscriptions : NetworkNakamaRequest<NetworkResultSubscriptions>
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CSend_003Ed__1 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public NetworkNakamaRequestSubscriptions _003C_003E4__this;

		public CancellationToken token;

		private HashSet<string> _003CactiveSubscriptions_003E5__2;

		private TaskAwaiter<IApiSubscriptionList> _003C_003Eu__1;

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

	public override string AnalyticsName => null;

	public NetworkNakamaRequestSubscriptions(NetworkNakamaContext context)
		: base((NetworkNakamaContext)null)
	{
	}

	[AsyncStateMachine(typeof(_003CSend_003Ed__1))]
	public override UniTask Send(CancellationToken token)
	{
		return default;
	}
}
