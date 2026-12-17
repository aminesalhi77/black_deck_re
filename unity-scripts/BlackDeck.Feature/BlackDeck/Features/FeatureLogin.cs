using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using BlackDeck.Network;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using JetBrains.Annotations;

namespace BlackDeck.Features;

[UsedImplicitly]
public sealed class FeatureLogin : FeatureBase, IFeatureLogin, IFeature
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass45_0
	{
		public (IAuthProvider provider, NetworkContext context) selected;

		internal bool _003CSelect_003Eb__1(AuthProvider providerCheck)
		{
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass47_0
	{
		public ConfigEnums.LoginProviderType type;

		internal bool _003CLink_003Eb__0(AuthProvider providerCheck)
		{
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass48_0
	{
		public ConfigEnums.LoginProviderType providerType;

		internal bool _003CUnLink_003Eb__0(AuthProvider providerCheck)
		{
			return false;
		}

		internal bool _003CUnLink_003Eb__1(NetworkPlayer.PlayerCredentials credentials)
		{
			return false;
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CCheckPlayFab_003Ed__43 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureLogin _003C_003E4__this;

		public CancellationToken cancellationToken;

		private AuthProvider _003CproviderMain_003E5__2;

		private UniTask.Awaiter _003C_003Eu__1;

		private UniTask<string>.Awaiter _003C_003Eu__2;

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
	private struct _003CCheckPlayFab_003Ed__62 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public AuthProvider providerMain;

		public string authToken;

		public FeatureLogin _003C_003E4__this;

		public CancellationToken cancellationToken;

		public NetworkContext context;

		private UniTask<NetworkRequestBase2<NetworkResultLogin>>.Awaiter _003C_003Eu__1;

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

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CCreateEmptyPlayFabLink_003Ed__63 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public NetworkContext nakamaContext;

		public CancellationToken cancellationToken;

		private UniTask<NetworkRequestBase2<NetworkResultEmpty>>.Awaiter _003C_003Eu__1;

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
	private struct _003CCreateNewAccount_003Ed__49 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureLogin _003C_003E4__this;

		public CancellationToken cancellationToken;

		private NetworkContext _003CcurrentContext_003E5__2;

		private string _003CnakamaBackendLinkId_003E5__3;

		private string _003CnakamaBackendLinkToken_003E5__4;

		private NetworkRequestBase2<NetworkResultLogin> _003CplayFabLoginResult_003E5__5;

		private UniTask<NetworkRequestBase2<NetworkResultLogin>>.Awaiter _003C_003Eu__1;

		private UniTask<NetworkRequestBase2<NetworkResultEmpty>>.Awaiter _003C_003Eu__2;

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
	private struct _003CLink_003Ed__47 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ConfigEnums.LoginProviderType type;

		public FeatureLogin _003C_003E4__this;

		public CancellationToken cancellationToken;

		private _003C_003Ec__DisplayClass47_0 _003C_003E8__1;

		private AuthProvider _003CproviderLink_003E5__2;

		private AuthProvider _003CproviderMain_003E5__3;

		private NetworkContext _003CcurrentContext_003E5__4;

		private NetworkRequestBase2<NetworkResultLogin> _003CnakamaLoginResult_003E5__5;

		private UniTask.Awaiter _003C_003Eu__1;

		private INetwork _003C_003E7__wrap5;

		private NetworkBackendApi _003C_003E7__wrap6;

		private ConfigEnums.LoginProviderType _003C_003E7__wrap7;

		private UniTask<string>.Awaiter _003C_003Eu__2;

		private UniTask<NetworkRequestBase2<NetworkResultLogin>>.Awaiter _003C_003Eu__3;

		private UniTask<NetworkRequestBase2<NetworkResultEmpty>>.Awaiter _003C_003Eu__4;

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
	private struct _003CLogin_003Ed__42 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<NetworkResultLogin> _003C_003Et__builder;

		public FeatureLogin _003C_003E4__this;

		public LoadBalancerSession loadBalancerSession;

		public CancellationToken cancellationToken;

		private AuthProvider _003CproviderMain_003E5__2;

		private string _003CauthToken_003E5__3;

		private UniTask.Awaiter _003C_003Eu__1;

		private UniTask<string>.Awaiter _003C_003Eu__2;

		private UniTask<NetworkRequestBase2<NetworkResultLogin>>.Awaiter _003C_003Eu__3;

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
	private struct _003CLoginNakama_003Ed__41 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<NetworkRequestBase2<NetworkResultLogin>> _003C_003Et__builder;

		public FeatureLogin _003C_003E4__this;

		public CancellationToken token;

		private AuthProvider _003CproviderMain_003E5__2;

		private UniTask.Awaiter _003C_003Eu__1;

		private UniTask<string>.Awaiter _003C_003Eu__2;

		private UniTask<NetworkRequestBase2<NetworkResultLogin>>.Awaiter _003C_003Eu__3;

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
	private struct _003COnLoading_003Ed__60 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureLogin _003C_003E4__this;

		public CancellationToken cancellationToken;

		private AuthProvider _003CproviderMain_003E5__2;

		private UniTask.Awaiter _003C_003Eu__1;

		private UniTask<string>.Awaiter _003C_003Eu__2;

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
	private struct _003CRelinkAuth_003Ed__44 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ConfigEnums.LoginProviderType providerType;

		public string token;

		public NetworkContext contextFrom;

		public NetworkContext contextTo;

		public CancellationToken cancellationToken;

		private UniTask<NetworkRequestBase2<NetworkResultEmpty>>.Awaiter _003C_003Eu__1;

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
	private struct _003CSelect_003Ed__45 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public (IAuthProvider provider, NetworkContext context) selected;

		public FeatureLogin _003C_003E4__this;

		public CancellationToken cancellationToken;

		public ConfigEnums.LoginSourceType source;

		public (IAuthProvider provider, NetworkContext context) rejected;

		private _003C_003Ec__DisplayClass45_0 _003C_003E8__1;

		private AuthProvider _003CproviderMain_003E5__2;

		private AuthProvider _003CproviderSelected_003E5__3;

		private NetworkContext _003CselectedContext_003E5__4;

		private UniTask.Awaiter _003C_003Eu__1;

		private NetworkContext _003CcurrentContext_003E5__5;

		private ConfigEnums.LoginProviderType _003C_003E7__wrap5;

		private UniTask<string>.Awaiter _003C_003Eu__2;

		private NetworkRequestBase2<NetworkResultLogin> _003CnakamaLoginResult_003E5__7;

		private UniTask<NetworkRequestBase2<NetworkResultLogin>>.Awaiter _003C_003Eu__3;

		private UniTask<NetworkRequestBase2<NetworkResultEmpty>>.Awaiter _003C_003Eu__4;

		private string _003ClinkToken_003E5__8;

		private INetwork _003C_003E7__wrap8;

		private NetworkBackendApi _003C_003E7__wrap9;

		private object _003C_003E7__wrap10;

		private int _003C_003E7__wrap11;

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
	private struct _003CTryLinkCurrentDeviceId_003Ed__61 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public IAuthProvider provider;

		public CancellationToken cancellationToken;

		public NetworkContext context;

		private string _003CdeviceId_003E5__2;

		private string _003CauthToken_003E5__3;

		private string _003Ckey_003E5__4;

		private int _003CvalueCheck_003E5__5;

		private NetworkRequestBase2<NetworkResultEmpty> _003Crequest_003E5__6;

		private UniTask<string>.Awaiter _003C_003Eu__1;

		private UniTask<NetworkRequestBase2<NetworkResultEmpty>>.Awaiter _003C_003Eu__2;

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
	private struct _003CUnLink_003Ed__48 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ConfigEnums.LoginProviderType providerType;

		public FeatureLogin _003C_003E4__this;

		public CancellationToken cancellationToken;

		private _003C_003Ec__DisplayClass48_0 _003C_003E8__1;

		private AuthProvider _003CproviderUnLink_003E5__2;

		private UniTask.Awaiter _003C_003Eu__1;

		private NetworkRequestBase2<NetworkResultLogin> _003CplayFabCheck_003E5__3;

		private UniTask<NetworkRequestBase2<NetworkResultLogin>>.Awaiter _003C_003Eu__2;

		private INetwork _003C_003E7__wrap3;

		private NetworkBackendApi _003C_003E7__wrap4;

		private ConfigEnums.LoginProviderType _003C_003E7__wrap5;

		private UniTask<string>.Awaiter _003C_003Eu__3;

		private UniTask<NetworkRequestBase2<NetworkResultEmpty>>.Awaiter _003C_003Eu__4;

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

	private static ILogger _logger;

	private AccountLoginButtonWindow _accountLoginButton;

	private readonly List<AuthProvider> _providers;

	[CompilerGenerated]
	private Action<ConfigEnums.LoginSourceType, IAuthProvider> m_OnLogin;

	[CompilerGenerated]
	private Action<ConfigEnums.LoginSourceType, IAuthProvider> m_OnLogout;

	[CompilerGenerated]
	private Action<ConfigEnums.LoginSourceType, (IAuthProvider, NetworkContext), (IAuthProvider, NetworkContext)> m_OnConflict;

	[CompilerGenerated]
	private Action<ConfigEnums.LoginSourceType, IAuthProvider, ConfigEnums.LoginErrorType> m_OnError;

	[CompilerGenerated]
	private Action m_OnPreloaderShow;

	[CompilerGenerated]
	private Action m_OnPreloaderHide;

	public LoadBalancerSession? LoadBalancerSession { get; private set; }

	private static ConfigEnums.LoginProviderType SecondProvider => ConfigEnums.LoginProviderType.None;

	private static ConfigEnums.LoginProviderType CrossProvider => ConfigEnums.LoginProviderType.None;

	public NetworkResultLogin LoginResult { get; protected set; }

	public IAuthProvider LoginProvider { get; protected set; }

	public event Action<ConfigEnums.LoginSourceType, IAuthProvider> OnLogin
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public event Action<ConfigEnums.LoginSourceType, IAuthProvider> OnLogout
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public event Action<ConfigEnums.LoginSourceType, (IAuthProvider, NetworkContext), (IAuthProvider, NetworkContext)> OnConflict
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public event Action<ConfigEnums.LoginSourceType, IAuthProvider, ConfigEnums.LoginErrorType> OnError
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public event Action OnPreloaderShow
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public event Action OnPreloaderHide
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public override void OnInitialized()
	{
	}

	public override void OnDispose()
	{
	}

	public void InvokeOnLogin(IEventBase eventBase)
	{
	}

	public void InvokeOnLogout(ConfigEnums.LoginSourceType sourceType, IAuthProvider providerType)
	{
	}

	internal void InvokeOnConflict(ConfigEnums.LoginSourceType type, (IAuthProvider, NetworkContext) current, (IAuthProvider, NetworkContext) alternative)
	{
	}

	internal void InvokeOnError(ConfigEnums.LoginSourceType type, IAuthProvider provider, ConfigEnums.LoginErrorType errorType)
	{
	}

	public void InvokeOnPreloaderShow()
	{
	}

	internal void InvokeOnPreloaderHide()
	{
	}

	private void LoginSuccess(IAuthProvider provider, NetworkResultLogin resultLogin)
	{
	}

	public bool IsLinked(ConfigEnums.LoginProviderType providerType)
	{
		return false;
	}

	public UniTask<string> GetDeviceId(CancellationToken cancellationToken)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CLoginNakama_003Ed__41))]
	public UniTask<NetworkRequestBase2<NetworkResultLogin>> LoginNakama(CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CLogin_003Ed__42))]
	public UniTask<NetworkResultLogin?> Login(LoadBalancerSession? loadBalancerSession, CancellationToken cancellationToken)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CCheckPlayFab_003Ed__43))]
	public UniTask CheckPlayFab(CancellationToken cancellationToken)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CRelinkAuth_003Ed__44))]
	private static UniTask RelinkAuth(ConfigEnums.LoginProviderType providerType, string token, NetworkContext contextFrom, NetworkContext contextTo, CancellationToken cancellationToken)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CSelect_003Ed__45))]
	public UniTask Select(ConfigEnums.LoginSourceType source, (IAuthProvider provider, NetworkContext context) selected, (IAuthProvider provider, NetworkContext context) rejected, CancellationToken cancellationToken)
	{
		return default;
	}

	public void Cancel(ConfigEnums.LoginProviderType type)
	{
	}

	[AsyncStateMachine(typeof(_003CLink_003Ed__47))]
	public UniTask Link(ConfigEnums.LoginProviderType type, ConfigEnums.LoginSourceType source, CancellationToken cancellationToken)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CUnLink_003Ed__48))]
	public UniTask UnLink(ConfigEnums.LoginProviderType providerType, CancellationToken cancellationToken)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CCreateNewAccount_003Ed__49))]
	public UniTask CreateNewAccount(CancellationToken cancellationToken)
	{
		return default;
	}

	public void TryShowLoginButton()
	{
	}

	public void HideLoginButton()
	{
	}

	[AsyncStateMachine(typeof(_003COnLoading_003Ed__60))]
	public UniTask OnLoading(CancellationToken cancellationToken)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CTryLinkCurrentDeviceId_003Ed__61))]
	private UniTask TryLinkCurrentDeviceId(IAuthProvider provider, NetworkContext context, CancellationToken cancellationToken)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CCheckPlayFab_003Ed__62))]
	private UniTask CheckPlayFab(NetworkContext context, AuthProvider providerMain, string authToken, CancellationToken cancellationToken)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CCreateEmptyPlayFabLink_003Ed__63))]
	private static UniTask CreateEmptyPlayFabLink(NetworkContext nakamaContext, CancellationToken cancellationToken)
	{
		return default;
	}

	private void Reconnect()
	{
	}

	private void DeleteSaveDataFolder()
	{
	}
}
