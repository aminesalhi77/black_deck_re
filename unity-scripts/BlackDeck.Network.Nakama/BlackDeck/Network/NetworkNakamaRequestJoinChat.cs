using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace BlackDeck.Network;

internal class NetworkNakamaRequestJoinChat : NetworkNakamaRequest<NetworkResultJoinChat>
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CSend_003Ed__2 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public NetworkNakamaRequestJoinChat _003C_003E4__this;

		public CancellationToken token;

		private UniTask<Nakama.IChannel>.Awaiter _003C_003Eu__1;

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

	private readonly string _guildId;

	public override string AnalyticsName => null;

	public NetworkNakamaRequestJoinChat(string guildId, NetworkNakamaContext context)
		: base((NetworkNakamaContext)null)
	{
	}

	[AsyncStateMachine(typeof(_003CSend_003Ed__2))]
	public override UniTask Send(CancellationToken token)
	{
		return default;
	}
}
