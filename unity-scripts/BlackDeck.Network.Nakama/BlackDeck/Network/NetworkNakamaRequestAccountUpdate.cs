using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace BlackDeck.Network;

internal sealed class NetworkNakamaRequestAccountUpdate : NetworkNakamaRequest<NetworkResultEmpty>
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CSend_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public NetworkNakamaRequestAccountUpdate _003C_003E4__this;

		public CancellationToken token;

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

	private readonly string _displayName;

	private readonly string _avatarUrl;

	private readonly string _langTag;

	public override string AnalyticsName => null;

	public NetworkNakamaRequestAccountUpdate(string displayName, string avatarUrl, string langTag, NetworkNakamaContext context)
		: base((NetworkNakamaContext)null)
	{
	}

	[AsyncStateMachine(typeof(_003CSend_003Ed__4))]
	public override UniTask Send(CancellationToken token)
	{
		return default;
	}
}
