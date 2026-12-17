using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Nakama;

namespace BlackDeck.Network;

internal class NetworkNakamaRequestWriteChatMessage : NetworkNakamaRequest<NetworkResultWriteChatMessage>
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CSend_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public NetworkNakamaRequestWriteChatMessage _003C_003E4__this;

		private TaskAwaiter<IChannelMessageAck> _003C_003Eu__1;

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

	private readonly string _channelId;

	private readonly string _message;

	private readonly int _type;

	private readonly int _protocol;

	public override string AnalyticsName => null;

	public NetworkNakamaRequestWriteChatMessage(string channelId, string message, int type, int protocol, NetworkNakamaContext context)
		: base((NetworkNakamaContext)null)
	{
	}

	[AsyncStateMachine(typeof(_003CSend_003Ed__5))]
	public override UniTask Send(CancellationToken token)
	{
		return default;
	}
}
