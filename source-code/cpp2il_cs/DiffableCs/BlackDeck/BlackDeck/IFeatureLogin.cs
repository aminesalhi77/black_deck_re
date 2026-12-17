namespace BlackDeck;

[NullableContext(1)]
public interface IFeatureLogin : IFeature
{

	[Nullable(new IL2CPP_TYPE_U1[] {1, 0, 1, 1, 0, 1, 1})]
	public event Action<LoginSourceType, ValueTuple`2<IAuthProvider, NetworkContext>, ValueTuple`2<IAuthProvider, NetworkContext>> OnConflict
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Action<LoginSourceType, IAuthProvider, LoginErrorType> OnError
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Action<LoginSourceType, IAuthProvider> OnLogin
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Action<LoginSourceType, IAuthProvider> OnLogout
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Action OnPreloaderHide
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Action OnPreloaderShow
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	[Nullable(2)]
	public LoadBalancerSession LoadBalancerSession
	{
		[NullableContext(2)]
		 get { } //Length: 0
	}

	public IAuthProvider LoginProvider
	{
		 get { } //Length: 0
	}

	public NetworkResultLogin LoginResult
	{
		 get { } //Length: 0
	}

	[CompilerGenerated]
	public void add_OnConflict(Action<LoginSourceType, ValueTuple`2<IAuthProvider, NetworkContext>, ValueTuple`2<IAuthProvider, NetworkContext>> value) { }

	[CompilerGenerated]
	public void add_OnError(Action<LoginSourceType, IAuthProvider, LoginErrorType> value) { }

	[CompilerGenerated]
	public void add_OnLogin(Action<LoginSourceType, IAuthProvider> value) { }

	[CompilerGenerated]
	public void add_OnLogout(Action<LoginSourceType, IAuthProvider> value) { }

	[CompilerGenerated]
	public void add_OnPreloaderHide(Action value) { }

	[CompilerGenerated]
	public void add_OnPreloaderShow(Action value) { }

	public void Cancel(LoginProviderType cancelProvider) { }

	public UniTask CreateNewAccount(CancellationToken token) { }

	[NullableContext(2)]
	public LoadBalancerSession get_LoadBalancerSession() { }

	public IAuthProvider get_LoginProvider() { }

	public NetworkResultLogin get_LoginResult() { }

	public UniTask<String> GetDeviceId(CancellationToken cancellationToken) { }

	public void HideLoginButton() { }

	public bool IsLinked(LoginProviderType providerType) { }

	public UniTask Link(LoginProviderType providerType, LoginSourceType sourceType, CancellationToken token) { }

	[NullableContext(2)]
	public UniTask<NetworkResultLogin> Login(LoadBalancerSession loadBalancerSession, CancellationToken token) { }

	public UniTask<NetworkRequestBase2`1<NetworkResultLogin>> LoginNakama(CancellationToken token) { }

	public UniTask OnLoading(CancellationToken cancellationToken) { }

	[CompilerGenerated]
	public void remove_OnConflict(Action<LoginSourceType, ValueTuple`2<IAuthProvider, NetworkContext>, ValueTuple`2<IAuthProvider, NetworkContext>> value) { }

	[CompilerGenerated]
	public void remove_OnError(Action<LoginSourceType, IAuthProvider, LoginErrorType> value) { }

	[CompilerGenerated]
	public void remove_OnLogin(Action<LoginSourceType, IAuthProvider> value) { }

	[CompilerGenerated]
	public void remove_OnLogout(Action<LoginSourceType, IAuthProvider> value) { }

	[CompilerGenerated]
	public void remove_OnPreloaderHide(Action value) { }

	[CompilerGenerated]
	public void remove_OnPreloaderShow(Action value) { }

	public UniTask Select(LoginSourceType source, ValueTuple<IAuthProvider, NetworkContext> selected, ValueTuple<IAuthProvider, NetworkContext> rejected, CancellationToken token) { }

	public void TryShowLoginButton() { }

	public UniTask UnLink(LoginProviderType providerType, CancellationToken token) { }

}

