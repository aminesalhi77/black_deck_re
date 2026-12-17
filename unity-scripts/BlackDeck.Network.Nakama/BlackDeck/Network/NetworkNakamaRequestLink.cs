using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Nakama;

namespace BlackDeck.Network;

internal sealed class NetworkNakamaRequestLink : NetworkNakamaRequest<NetworkResultEmpty>
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CSend_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public NetworkNakamaRequestLink _003C_003E4__this;

		public CancellationToken token;

		private IClient _003Cclient_003E5__2;

		private ISession _003Csession_003E5__3;

		private IApiAccount _003Caccount_003E5__4;

		private TaskAwaiter _003C_003Eu__1;

		private TaskAwaiter<IApiAccount> _003C_003Eu__2;

		private UniTask<Newtonsoft.Json.Linq.JObject?>.Awaiter _003C_003Eu__3;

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

	public ConfigEnums.LoginProviderType Type { get; private set; }

	public string Token { get; private set; }

	public override string AnalyticsName => null;

	public NetworkNakamaRequestLink(ConfigEnums.LoginProviderType type, string token, NetworkNakamaContext context)
		: base((NetworkNakamaContext)null)
	{
	}

	[AsyncStateMachine(typeof(_003CSend_003Ed__9))]
	public override UniTask Send(CancellationToken token)
	{
		return default;
	}
}
