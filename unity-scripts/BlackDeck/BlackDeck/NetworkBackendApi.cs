using System;
using System.Collections.Generic;
using System.Threading;
using BlackDeck.Network;
using Cysharp.Threading.Tasks;

namespace BlackDeck;

public abstract class NetworkBackendApi
{
	private List<string> NonRetryRequests;

	public string RpcLogAuth => null;

	public string RpcArenaBattleBegan => null;

	public string RpcArenaRefresh => null;

	public string RpcArenaInfo => null;

	public string RpcLiveOpsRequest => null;

	public string RpcProfileGet => null;

	public string RpcProfileSync => null;

	public string RpcProfileCheck => null;

	public string RpcConfigsGetStartup => null;

	public string RpcOfferwallGet => null;

	public string RpcGuildWarBattleComplete => null;

	public string RpcGuildWarGodBattleComplete => null;

	public bool IsUpdateLoadBalancerSessionInProgress { get; protected set; }

	public abstract string Name { get; }

	public INetworkRealtimeSubsystem RealtimeSubsystem { get; protected set; }

	public int GetRequestSize<TParams>(TParams parameters) where TParams : notnull, NetworkParametersBase
	{
		return 0;
	}

	public abstract NetworkRequestBase2<TResult> CallBackend<TResult>(string functionName, NetworkParametersBase parameters, NetworkContext context) where TResult : notnull, NetworkBackendResult, new();

	public abstract NetworkRequestBase2<NetworkResultEmpty> RequestRegisterRemoteNotification(string token, NetworkContext context);

	public abstract NetworkRequestBase2<NetworkResultEmpty> RequestUpdateAvatar(string url, NetworkContext context);

	public abstract NetworkRequestBase2<NetworkResultEmpty> RequestUpdateTitleDisplayName(string name, NetworkContext context);

	public abstract NetworkRequestBase2<NetworkResultLogin> RequestLogin(ConfigEnums.LoginProviderType type, string token, bool createAccount, LoadBalancerSession? loadBalancerSession);

	public abstract NetworkRequestBase2<NetworkResultEmpty> RequestLink(ConfigEnums.LoginProviderType providerType, string token, NetworkContext context);

	public abstract NetworkRequestBase2<NetworkResultEmpty> RequestUnlink(ConfigEnums.LoginProviderType providerType, string token, NetworkContext context);

	public abstract NetworkRequestBase2<NetworkResultEmpty> RequestBackendLink(string id, string token, bool delete, NetworkContext context);

	public virtual NetworkRequestBase2<NetworkResultEmpty> RequestLogAuth(ConfigEnums.LoginProviderType type, string token, string accountFrom, string accountTo, NetworkContext context)
	{
		return null;
	}

	public abstract NetworkRequestBase2<NetworkResultAccountInfo> RequestAccountInfo(NetworkContext context);

	public abstract NetworkRequestBase2<NetworkResultInventory> RequestValidatePurchase(IapTransaction transaction, IReadOnlyList<IDataModelItem> loot, float price, bool isSubscription, string packId, string offerId, bool isTestPurchase, NetworkContext context);

	public abstract NetworkRequestBase2<NetworkResultInventory> RequestInventory(bool isAll, NetworkContext context);

	public abstract NetworkRequestBase2<NetworkResultConsumeItem> RequestConsumeItem(string item, NetworkContext context);

	public virtual NetworkRequestBase2<NetworkResultEmpty> RequestArenaBattleBegan(IDataModelArenaPlayer player, NetworkContext context)
	{
		return null;
	}

	public virtual NetworkRequestBase2<NetworkResultArenaRefresh> RequestArenaRefresh(NetworkParametersArenaRefresh parameters, NetworkContext context)
	{
		return null;
	}

	public virtual NetworkRequestBase2<NetworkResultArenaInfo> RequestArenaInfo(IReadOnlyList<string> playersIds, IReadOnlyList<bool> excludeCardsAttack, IReadOnlyList<bool> excludeCardsDefend, bool isGuildInfo, List<string> decks, NetworkContext context)
	{
		return null;
	}

	public virtual NetworkRequestBase2<NetworkResultLiveOps> RequestLiveOps(IReadOnlyList<string> liveOpsIds, NetworkContext context)
	{
		return null;
	}

	public virtual NetworkRequestBase2<NetworkResultProfileGet> RequestProfileGet(string place, IReadOnlyDictionary<string, bool>? sentData, IReadOnlyDictionary<string, string>? localData, bool isCompressed, NetworkContext context)
	{
		return null;
	}

	public abstract NetworkRequestBase2<NetworkResultConfigsGetStartup> RequestConfigsGetStartup(NetworkParametersBase parameters, LoadBalancerSession? loadBalancerSession);

	public virtual NetworkRequestBase2<NetworkResultProfileSync> RequestProfileSync(NetworkParametersProfileSync parameters, NetworkContext context, string version = null)
	{
		return null;
	}

	public abstract NetworkRequestBase2<NetworkResultSubscriptions> RequestSubscriptions(NetworkContext context);

	public virtual NetworkRequestBase2<NetworkResultProfileCheck> RequestProfileCheck(string bundleName, IReadOnlyDictionary<string, ulong> revisions, NetworkContext context)
	{
		return null;
	}

	public NetworkRequestBase2<NetworkResultEmpty> RequestDecksSync(IReadOnlyList<NetworkPlayerDeck> decks, NetworkContext context)
	{
		return null;
	}

	public NetworkRequestBase2<NetworkResultDecksGet> RequestDecksGet(IReadOnlyList<string> decks, NetworkContext context)
	{
		return null;
	}

	public abstract NetworkRequestBase2<NetworkResultEmpty> RequestProfileDelete(NetworkContext context);

	public abstract NetworkRequestBase2<NetworkResultEmpty> RequestNotificationPushSend(string targetUser, string pushType, bool withDelay, bool doChecks, NetworkContext context);

	public abstract NetworkRequestBase2<NetworkResultEmpty> RequestLanguageChange(string language, NetworkContext context);

	public abstract NetworkRequestBase2<NetworkResultEmpty> RequestNotificationSettingsChange(bool disableNotifications, int timeZoneShiftMinutes, NetworkContext context);

	public abstract NetworkRequestBase2<NetworkResultEmpty> RequestNotificationTokenUpdate(string token, NetworkContext context);

	public abstract NetworkRequestBase2<NetworkResultOfferwallGet> RequestOfferwallGet(NetworkContext context);

	public abstract NetworkRequestBase2<NetworkResultOfferwallLoot> RequestOfferwallLoot(NetworkParametersOfferwallLoot parameters, NetworkContext context);

	public abstract NetworkRequestBase2<NetworkResultCdnConfig> CdnConfigGet(string[] tags, NetworkContext context);

	public abstract NetworkRequestBase2<NetworkResultEmpty> RequestNotificationSettings(bool isNotificationEnable, int timezoneMinutes, NetworkContext context);

	public virtual void OnInitialize()
	{
	}

	public virtual void Setup()
	{
	}

	public abstract UniTaskVoid OnDestroy(NetworkContext networkContext);

	public abstract UniTask CheckSession(NetworkContext networkContext, CancellationToken token);

	public abstract UniTask RefreshSession(NetworkContext networkContext, CancellationToken cancellationToken);

	public abstract UniTask ReLoginSession(NetworkContext networkContext, CancellationToken cancellationToken);

	public abstract UniTask UpdateLoadBalancerSession(NetworkContext networkContext, CancellationToken cancellationToken);

	public abstract UniTask<(DateTime, TimeSpan, bool)> GetServerTime(NetworkContext networkContext, CancellationToken token);

	public virtual void SetContext(NetworkContext context)
	{
	}

	public bool CanRequestBeSkipped(string url)
	{
		return false;
	}
}
