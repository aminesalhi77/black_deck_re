using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Nakama;

namespace BlackDeck.Network;

internal sealed class NetworkNakamaRequestBackendLink : NetworkNakamaRequest<NetworkResultEmpty>
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CSend_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public NetworkNakamaRequestBackendLink _003C_003E4__this;

		public CancellationToken token;

		private IClient _003Cclient_003E5__2;

		private ISession _003Csession_003E5__3;

		private IApiAccount _003Caccount_003E5__4;

		private TaskAwaiter _003C_003Eu__1;

		private UniTask.Awaiter _003C_003Eu__2;

		private TaskAwaiter<IApiAccount> _003C_003Eu__3;

		private UniTask<Newtonsoft.Json.Linq.JObject?>.Awaiter _003C_003Eu__4;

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

	private string Id { get; }

	private string Token { get; }

	private bool Delete { get; }

	public override string AnalyticsName => null;

	public NetworkNakamaRequestBackendLink(string id, string token, bool delete, NetworkNakamaContext context)
		: base((NetworkNakamaContext)null)
	{
	}

	[AsyncStateMachine(typeof(_003CSend_003Ed__10))]
	public override UniTask Send(CancellationToken token)
	{
		return default;
	}
}
