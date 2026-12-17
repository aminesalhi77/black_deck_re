using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace BlackDeck.Features;

internal class AuthProviderDeviceAndroid : AuthProvider, IDeviceIdAuthProvider
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CGetToken_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<string> _003C_003Et__builder;

		public AuthProviderDeviceAndroid _003C_003E4__this;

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

	public const string DEVICE_ID_KEY = "DEVICE_ID";

	public override bool IsInit => false;

	public override bool IsAuth => false;

	public string DeviceId => null;

	public override string Icon => null;

	public override ConfigEnums.LoginProviderType Type => ConfigEnums.LoginProviderType.None;

	public override void Init(bool force)
	{
	}

	public override UniTask Auth(bool force, CancellationToken token)
	{
		return default;
	}

	internal override void Logout()
	{
	}

	internal override void Cancel()
	{
	}

	[AsyncStateMachine(typeof(_003CGetToken_003Ed__15))]
	public override UniTask<string> GetToken(CancellationToken cancellationToken)
	{
		return default;
	}
}
