using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace BlackDeck.Features;

internal sealed class AuthProviderGooglePlay : AuthProvider
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CAuth_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CancellationToken token;

		public AuthProviderGooglePlay _003C_003E4__this;

		private UniTask<(int winArgumentIndex, GooglePlayGames.BasicApi.SignInStatus result1, BlackDeck.Network.NetworkError result2)>.Awaiter _003C_003Eu__1;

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
	private struct _003CGetToken_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<string> _003C_003Et__builder;

		public CancellationToken cancellationToken;

		public AuthProviderGooglePlay _003C_003E4__this;

		private UniTask<(int winArgumentIndex, string result1, BlackDeck.Network.NetworkError result2)>.Awaiter _003C_003Eu__1;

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
	private struct _003CInit_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncVoidMethodBuilder _003C_003Et__builder;

		public AuthProviderGooglePlay _003C_003E4__this;

		public bool force;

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

	private bool _isInit;

	private bool _isAuth;

	public override bool IsInit => false;

	public override bool IsAuth => false;

	public override ConfigEnums.LoginProviderType Type => ConfigEnums.LoginProviderType.None;

	[AsyncStateMachine(typeof(_003CInit_003Ed__8))]
	public override void Init(bool force)
	{
	}

	[AsyncStateMachine(typeof(_003CAuth_003Ed__9))]
	public override UniTask Auth(bool force, CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CGetToken_003Ed__10))]
	public override UniTask<string> GetToken(CancellationToken cancellationToken)
	{
		return default;
	}

	internal override void Logout()
	{
	}
}
