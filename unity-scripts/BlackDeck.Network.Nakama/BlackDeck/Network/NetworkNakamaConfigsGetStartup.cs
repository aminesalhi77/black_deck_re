using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnityEngine.Networking;

namespace BlackDeck.Network;

internal sealed class NetworkNakamaConfigsGetStartup : NetworkNakamaRequestNoContext<NetworkResultConfigsGetStartup>
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CSend_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public NetworkNakamaConfigsGetStartup _003C_003E4__this;

		public CancellationToken token;

		private SayKitNetworkConfig _003Csettings_003E5__2;

		private int _003Ccount_003E5__3;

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
	private struct _003CSendRequest_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public NetworkNakamaConfigsGetStartup _003C_003E4__this;

		public SayKitNetworkConfig settings;

		public CancellationToken token;

		private string _003Cjson_003E5__2;

		private UnityWebRequest _003Crequest_003E5__3;

		private UniTask<UnityWebRequest>.Awaiter _003C_003Eu__1;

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

	private NetworkParametersBase Parameters { get; }

	private LoadBalancerSession? LoadBalancerSession { get; }

	public NetworkNakamaConfigsGetStartup(NetworkParametersBase parameters, LoadBalancerSession? loadBalancerSession)
	{
	}

	[AsyncStateMachine(typeof(_003CSend_003Ed__9))]
	public override UniTask Send(CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CSendRequest_003Ed__10))]
	private UniTask SendRequest(SayKitNetworkConfig settings, CancellationToken token)
	{
		return default;
	}
}
