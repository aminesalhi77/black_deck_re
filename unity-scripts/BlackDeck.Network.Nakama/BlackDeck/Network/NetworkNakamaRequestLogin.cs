using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using JetBrains.Annotations;
using Nakama;

namespace BlackDeck.Network;

[Serializable]
internal sealed class NetworkNakamaRequestLogin : NetworkNakamaRequestNoContext<NetworkResultLogin>
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CRequestAccount_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<IApiAccount> _003C_003Et__builder;

		public IClient client;

		public ISession session;

		public CancellationToken cancellationToken;

		private TaskAwaiter<IApiAccount> _003C_003Eu__1;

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
	private struct _003CRequestUpdateAccount_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public ISession session;

		public bool create;

		public IClient client;

		public string displayName;

		public string lang;

		public CancellationToken cancellationToken;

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

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CSend_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public NetworkNakamaRequestLogin _003C_003E4__this;

		public CancellationToken token;

		private IClient _003Cclient_003E5__2;

		private ISession _003Csession_003E5__3;

		private NetworkNakamaTimeTracker _003CtimeTracker_003E5__4;

		private TaskAwaiter<ISession> _003C_003Eu__1;

		private UniTask<(IApiAccount, Newtonsoft.Json.Linq.JObject, bool)>.Awaiter _003C_003Eu__2;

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

	public string Token { get; private set; }

	public LoadBalancerSession? LoadBalancerSession { get; }

	public bool CreateAccount { get; private set; }

	public ConfigEnums.LoginProviderType Type { get; private set; }

	public override string AnalyticsName => null;

	public NetworkNakamaRequestLogin(ConfigEnums.LoginProviderType type, [NotNull] string token, LoadBalancerSession? loadBalancerSession, bool createAccount)
	{
	}

	[AsyncStateMachine(typeof(_003CSend_003Ed__16))]
	public override UniTask Send(CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CRequestAccount_003Ed__17))]
	private static UniTask<IApiAccount> RequestAccount(IClient client, ISession session, CancellationToken cancellationToken)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CRequestUpdateAccount_003Ed__18))]
	private static UniTask<bool> RequestUpdateAccount(IClient client, ISession session, bool create, string displayName, string lang, CancellationToken cancellationToken)
	{
		return default;
	}
}
