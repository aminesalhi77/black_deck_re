using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using JetBrains.Annotations;
using Nakama;

namespace BlackDeck.Network;

internal sealed class NetworkNakamaRequestRpc<TResult> : NetworkNakamaRequest<TResult> where TResult : notnull, NetworkBackendResult
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CSend_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public NetworkNakamaRequestRpc<TResult> _003C_003E4__this;

		public CancellationToken token;

		private SayKitNetworkConfig _003Csettings_003E5__2;

		private bool _003CisSuccess_003E5__3;

		private IApiRpc _003Cresponse_003E5__4;

		private TResult _003Cresult_003E5__5;

		private TaskAwaiter<IApiRpc> _003C_003Eu__1;

		private string[] _003Csplit_003E5__6;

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

	private NetworkParametersBase Parameters { get; }

	private string RpcName { get; }

	public override bool IsCheck => false;

	public override string AnalyticsName => null;

	public NetworkNakamaRequestRpc([NotNull] string rpcName, [NotNull] NetworkParametersBase parameters, NetworkNakamaContext context)
		: base((NetworkNakamaContext)null)
	{
	}

	[AsyncStateMachine(typeof(NetworkNakamaRequestRpc<>._003CSend_003Ed__9))]
	public override UniTask Send(CancellationToken token)
	{
		return default;
	}

	protected override void Retry(int retryNumber, Retry retryInfo)
	{
	}
}
