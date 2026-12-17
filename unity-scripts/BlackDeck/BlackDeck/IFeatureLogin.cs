using System;
using System.Threading;
using BlackDeck.Network;
using Cysharp.Threading.Tasks;

namespace BlackDeck;

public interface IFeatureLogin : IFeature
{
	LoadBalancerSession? LoadBalancerSession { get; }

	NetworkResultLogin LoginResult { get; }

	IAuthProvider LoginProvider { get; }

	event Action<ConfigEnums.LoginSourceType, IAuthProvider> OnLogin;

	event Action<ConfigEnums.LoginSourceType, IAuthProvider> OnLogout;

	event Action<ConfigEnums.LoginSourceType, (IAuthProvider, NetworkContext), (IAuthProvider, NetworkContext)> OnConflict;

	event Action<ConfigEnums.LoginSourceType, IAuthProvider, ConfigEnums.LoginErrorType> OnError;

	event Action OnPreloaderShow;

	event Action OnPreloaderHide;

	bool IsLinked(ConfigEnums.LoginProviderType providerType);

	UniTask<string> GetDeviceId(CancellationToken cancellationToken);

	UniTask<NetworkRequestBase2<NetworkResultLogin>> LoginNakama(CancellationToken token);

	UniTask<NetworkResultLogin?> Login(LoadBalancerSession? loadBalancerSession, CancellationToken token);

	UniTask Select(ConfigEnums.LoginSourceType source, (IAuthProvider provider, NetworkContext context) selected, (IAuthProvider provider, NetworkContext context) rejected, CancellationToken token);

	void Cancel(ConfigEnums.LoginProviderType cancelProvider);

	UniTask Link(ConfigEnums.LoginProviderType providerType, ConfigEnums.LoginSourceType sourceType, CancellationToken token);

	UniTask UnLink(ConfigEnums.LoginProviderType providerType, CancellationToken token);

	UniTask CreateNewAccount(CancellationToken token);

	void TryShowLoginButton();

	void HideLoginButton();

	UniTask OnLoading(CancellationToken cancellationToken);
}
