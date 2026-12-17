using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnityEngine.Networking;

namespace BlackDeck;

public class LoadBalancerSession
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CCreate_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<LoadBalancerSession> _003C_003Et__builder;

		public CancellationToken token;

		private LoadBalancerSession _003CloadBalancerSession_003E5__2;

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
	private struct _003CUpdate_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LoadBalancerSession _003C_003E4__this;

		public CancellationToken cancellationToken;

		private SayKitNetworkConfig _003Csettings_003E5__2;

		private int _003Ci_003E5__3;

		private UnityWebRequest _003Crequest_003E5__4;

		private object _003C_003E7__wrap4;

		private int _003C_003E7__wrap5;

		private UniTask<UnityWebRequest>.Awaiter _003C_003Eu__1;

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

	public const string HEADER_KEY = "load-balancer-session-id";

	public string Id { get; private set; }

	private LoadBalancerSession()
	{
	}

	[AsyncStateMachine(typeof(_003CUpdate_003Ed__6))]
	public virtual UniTask Update(CancellationToken cancellationToken)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CCreate_003Ed__7))]
	public static UniTask<LoadBalancerSession> Create(CancellationToken token)
	{
		return default;
	}
}
