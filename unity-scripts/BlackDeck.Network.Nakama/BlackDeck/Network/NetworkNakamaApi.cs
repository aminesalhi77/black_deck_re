using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using JetBrains.Annotations;
using Nakama;
using Newtonsoft.Json;
using UnityEngine.Networking;

namespace BlackDeck.Network;

[UsedImplicitly]
public sealed class NetworkNakamaApi : NetworkBackendApi, INetworkBackendMailApi, INetworkBackendGuildsApi
{
	[Serializable]
	private class NotificationPushParams : NetworkParametersBase
	{
		[JsonProperty("TargetUser")]
		public string targetUser;

		[JsonProperty("PushType")]
		public string pushType;

		[JsonProperty("DoChecks")]
		public bool doChecks;

		[JsonProperty("WithDelay")]
		public bool withDelay;
	}

	[Serializable]
	private class NotificationSettingsParams : NetworkParametersBase
	{
		[JsonProperty("DisableNotifications")]
		public bool disableNotifications;

		[JsonProperty("TimeZoneShiftMinutes")]
		public int timeZoneShiftMinutes;
	}

	[Serializable]
	private class NotificationTokenParams : NetworkParametersBase
	{
		[JsonProperty("Token")]
		public string token;
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CCheckSession_003Ed__36 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public NetworkContext networkContext;

		public NetworkNakamaApi _003C_003E4__this;

		public CancellationToken cancellationToken;

		private NetworkNakamaContext _003CnakamaContext_003E5__2;

		private (DateTime time, TimeSpan cheatTimeShift, bool isRemote) _003CserverTime_003E5__3;

		private UniTask<(DateTime time, TimeSpan cheatTimeShift, bool isRemote)>.Awaiter _003C_003Eu__1;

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
	private struct _003CGetServerTime_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<(DateTime time, TimeSpan cheatTimeShift, bool isRemote)> _003C_003Et__builder;

		public NetworkNakamaApi _003C_003E4__this;

		public NetworkContext networkContext;

		public CancellationToken token;

		private DateTime _003Ctime_003E5__2;

		private UnityWebRequest _003Crequest_003E5__3;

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
	private struct _003COnDestroy_003Ed__34 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public NetworkContext networkContext;

		public NetworkNakamaApi _003C_003E4__this;

		private NetworkNakamaContext _003CnakamaContext_003E5__2;

		private UniTask<(DateTime time, TimeSpan cheatTimeShift, bool isRemote)>.Awaiter _003C_003Eu__1;

		private TaskAwaiter _003C_003Eu__2;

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
	private struct _003CRefreshSession_003Ed__39 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public NetworkContext networkContext;

		public CancellationToken cancellationToken;

		public NetworkNakamaApi _003C_003E4__this;

		private NetworkNakamaContext _003CnakamaContext_003E5__2;

		private bool _003CneedRelogin_003E5__3;

		private TaskAwaiter<ISession> _003C_003Eu__1;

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
	private struct _003CSendWebRequest_003Ed__74 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UnityWebRequest webRequest;

		public CancellationToken cancellationToken;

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

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CSessionReLogin_003Ed__35 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public NetworkNakamaContext nakamaContext;

		public CancellationToken cancellationToken;

		private TaskAwaiter<ISession> _003C_003Eu__1;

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
	private struct _003CUpdateLoadBalancerSession_003Ed__38 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public NetworkContext networkContext;

		public NetworkNakamaApi _003C_003E4__this;

		public CancellationToken cancellationToken;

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

	private TimeSpan _delta;

	private float _realtimePreviousRequest;

	private static string _guid;

	public override string Name => null;

	public static string NetworkSession => null;

	[AsyncStateMachine(typeof(_003CGetServerTime_003Ed__7))]
	public override UniTask<(DateTime, TimeSpan, bool)> GetServerTime(NetworkContext networkContext, CancellationToken token)
	{
		return default;
	}

	public override void SetContext(NetworkContext context)
	{
	}

	public override NetworkRequestBase2<TResult> CallBackend<TResult>(string functionName, NetworkParametersBase parameters, NetworkContext context)
	{
		return null;
	}

	public override NetworkRequestBase2<NetworkResultEmpty> RequestUpdateAvatar(string url, NetworkContext context)
	{
		return null;
	}

	public override NetworkRequestBase2<NetworkResultEmpty> RequestUpdateTitleDisplayName(string name, NetworkContext context)
	{
		return null;
	}

	public override NetworkRequestBase2<NetworkResultLogin> RequestLogin(ConfigEnums.LoginProviderType type, string token, bool createAccount, LoadBalancerSession? loadBalancerSession)
	{
		return null;
	}

	public override NetworkRequestBase2<NetworkResultEmpty> RequestLink(ConfigEnums.LoginProviderType type, string token, NetworkContext context)
	{
		return null;
	}

	public override NetworkRequestBase2<NetworkResultEmpty> RequestUnlink(ConfigEnums.LoginProviderType type, string token, NetworkContext context)
	{
		return null;
	}

	public override NetworkRequestBase2<NetworkResultEmpty> RequestBackendLink(string id, string token, bool delete, NetworkContext context)
	{
		return null;
	}

	public override NetworkRequestBase2<NetworkResultAccountInfo> RequestAccountInfo(NetworkContext context)
	{
		return null;
	}

	public override NetworkRequestBase2<NetworkResultInventory> RequestValidatePurchase(IapTransaction transaction, IReadOnlyList<IDataModelItem> loot, float price, bool isSubscription, string packId, string offerId, bool isTestPurchase, NetworkContext context)
	{
		return null;
	}

	public override NetworkRequestBase2<NetworkResultInventory> RequestInventory(bool isAll, NetworkContext context)
	{
		return null;
	}

	public override NetworkRequestBase2<NetworkResultConsumeItem> RequestConsumeItem(string itemId, NetworkContext context)
	{
		return null;
	}

	public override NetworkRequestBase2<NetworkResultEmpty> RequestLanguageChange(string language, NetworkContext context)
	{
		return null;
	}

	public override NetworkRequestBase2<NetworkResultEmpty> RequestProfileDelete(NetworkContext context)
	{
		return null;
	}

	public override NetworkRequestBase2<NetworkResultEmpty> RequestNotificationPushSend(string targetUser, string pushType, bool withDelay, bool doChecks, NetworkContext context)
	{
		return null;
	}

	public override NetworkRequestBase2<NetworkResultEmpty> RequestNotificationSettingsChange(bool disableNotifications, int timeZoneShiftMinutes, NetworkContext context)
	{
		return null;
	}

	public override NetworkRequestBase2<NetworkResultEmpty> RequestNotificationTokenUpdate(string token, NetworkContext context)
	{
		return null;
	}

	public override NetworkRequestBase2<NetworkResultOfferwallGet> RequestOfferwallGet(NetworkContext context)
	{
		return null;
	}

	public override NetworkRequestBase2<NetworkResultOfferwallLoot> RequestOfferwallLoot(NetworkParametersOfferwallLoot parameters, NetworkContext context)
	{
		return null;
	}

	public override NetworkRequestBase2<NetworkResultCdnConfig> CdnConfigGet(string[] tags, NetworkContext context)
	{
		return null;
	}

	public NetworkRequestBase2<NetworkMailResponse> RequestMailCheck(NetworkContext context)
	{
		return null;
	}

	public NetworkRequestBase2<NetworkResultEmpty> RequestMailDelete(List<string> mailIds, NetworkContext context)
	{
		return null;
	}

	public override NetworkRequestBase2<NetworkResultEmpty> RequestNotificationSettings(bool isNotificationEnable, int timezoneMinutes, NetworkContext context)
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003COnDestroy_003Ed__34))]
	public override UniTaskVoid OnDestroy(NetworkContext networkContext)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CSessionReLogin_003Ed__35))]
	private UniTask SessionReLogin(NetworkNakamaContext nakamaContext, CancellationToken cancellationToken)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CCheckSession_003Ed__36))]
	public override UniTask CheckSession(NetworkContext networkContext, CancellationToken cancellationToken)
	{
		return default;
	}

	public override UniTask ReLoginSession(NetworkContext networkContext, CancellationToken cancellationToken)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CUpdateLoadBalancerSession_003Ed__38))]
	public override UniTask UpdateLoadBalancerSession(NetworkContext networkContext, CancellationToken cancellationToken)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CRefreshSession_003Ed__39))]
	public override UniTask RefreshSession(NetworkContext networkContext, CancellationToken cancellationToken)
	{
		return default;
	}

	public override NetworkRequestBase2<NetworkResultEmpty> RequestRegisterRemoteNotification(string token, NetworkContext context)
	{
		return null;
	}

	public NetworkRequestBase2<NetworkResultGuildSearch> RequestGuildSearch(string nameFilter, bool? isOpen, string language, int limit, string cursor, NetworkContext context)
	{
		return null;
	}

	public NetworkRequestBase2<NetworkResultGuildCreate> RequestGuildCreate(string name, string description, string avatarUrl, bool isOpen, int minRank, string language, int maxCount, int shard, NetworkContext context)
	{
		return null;
	}

	public NetworkRequestBase2<NetworkResultGuildInfo> RequestGuildInfo(string guildId, List<NetworkGuildBossRevision> revisions, bool disableSendWars, NetworkContext context)
	{
		return null;
	}

	public NetworkRequestBase2<NetworkResultGuildAutoJoin> RequestGuildAutoJoin(string language, NetworkContext context)
	{
		return null;
	}

	public NetworkRequestBase2<NetworkResultGuildJoin> RequestGuildJoinRequest(string guildId, string requestMessage, NetworkContext context)
	{
		return null;
	}

	public NetworkRequestBase2<NetworkResultEmpty> RequestGuildJoinAccept(string userId, string messageId, NetworkContext context)
	{
		return null;
	}

	public NetworkRequestBase2<NetworkResultEmpty> RequestGuildJoinReject(string userId, string messageId, long banDuration, NetworkContext context)
	{
		return null;
	}

	public NetworkRequestBase2<NetworkResultEmpty> RequestGuildEdit(string name, string description, string avatarUrl, bool isOpen, int minRank, string language, int maxCount, NetworkContext context)
	{
		return null;
	}

	public NetworkRequestBase2<NetworkResultEmpty> RequestGuildUserPromote(string userId, NetworkContext context)
	{
		return null;
	}

	public NetworkRequestBase2<NetworkResultEmpty> RequestGuildUserDemote(string userId, long banDuration, bool clearMessages, NetworkContext context)
	{
		return null;
	}

	public NetworkRequestBase2<NetworkResultGuildInfo> RequestGuildLeave(NetworkContext context)
	{
		return null;
	}

	public NetworkRequestBase2<NetworkResultUserInfo> RequestGuildNextLeaderInfo(NetworkContext context)
	{
		return null;
	}

	public NetworkRequestBase2<NetworkResultEmpty> RequestGuildAnnouncementUpdate(string message, NetworkContext context)
	{
		return null;
	}

	public NetworkRequestBase2<NetworkResultJoinChat> RequestJoinChat(string guildId, NetworkContext context)
	{
		return null;
	}

	public override NetworkRequestBase2<NetworkResultConfigsGetStartup> RequestConfigsGetStartup(NetworkParametersBase parameters, LoadBalancerSession? loadBalancerSession)
	{
		return null;
	}

	public override NetworkRequestBase2<NetworkResultSubscriptions> RequestSubscriptions(NetworkContext context)
	{
		return null;
	}

	public NetworkRequestBase2<NetworkResultListChannelMessages> RequestListChannelMessages(string channelId, int limit, bool forward, string cursor, NetworkContext context)
	{
		return null;
	}

	public NetworkRequestBase2<NetworkResultEmpty> RequestSendChatMessage(string message, NetworkContext context)
	{
		return null;
	}

	public NetworkRequestBase2<NetworkResultFragmentsHelp> RequestFragmentsHelp(int maxFragmentsCount, string cardId, string currentMessageId, NetworkContext context)
	{
		return null;
	}

	public NetworkRequestBase2<NetworkResultFragmentsSendHelp> RequestFragmentsSendHelp(string targetUser, string messageId, int count, int addExp, NetworkContext context)
	{
		return null;
	}

	public NetworkRequestBase2<NetworkResultRemoveFragmentsHelp> RequestRemoveFragmentsHelp(string messageId, NetworkContext context)
	{
		return null;
	}

	public NetworkRequestBase2<NetworkResultGuildBossAddDamage> RequestGuildBossAddDamage(ConfigEnums.GuildBossType type, ConfigEnums.GuildBossDifficulty difficulty, long damage, int maxHp, int revision, NetworkContext context)
	{
		return null;
	}

	public NetworkRequestBase2<NetworkResultGuildBossUsersDamage> RequestGuildBossUsersDamage(ConfigEnums.GuildBossType type, ConfigEnums.GuildBossDifficulty difficulty, int revision, NetworkContext context)
	{
		return null;
	}

	public NetworkRequestBase2<NetworkResultEmpty> RequestGuildAddExp(int addExp, int maxExp, NetworkContext context)
	{
		return null;
	}

	public NetworkRequestBase2<NetworkResultGuildWarBattleResult> RequestGuildWarBattleBegan(string warId, string userIdAttacker, string userIdDefender, string userDeckIdAttacker, string userDeckIdDefender, int userDpAttacker, int userDpDefender, int position, string attackGuildId, int attackCooldown, int battleStartDpDefender, NetworkContext context)
	{
		return null;
	}

	public NetworkRequestBase2<NetworkResultGuildWarBattleResult> RequestGuildWarGodBattleBegan(string warId, string userIdAttacker, string userIdDefender, string userDeckIdAttacker, string userDeckIdDefender, int userDpAttacker, int userDpDefender, int position, string attackGuildId, int attackCooldown, int battleStartDpDefender, int userAltarHpDefender, int battleStartAltarHpDefender, NetworkContext context)
	{
		return null;
	}

	public NetworkRequestBase2<NetworkResultGuildWarBattleEmptyResult> RequestGuildWarBattleEmpty(string warId, List<NetworkGuildWarAction> actions, NetworkContext context)
	{
		return null;
	}

	public NetworkRequestBase2<NetworkResultGuildWarBattleResult> RequestGuildWarBattleComplete(NetworkGuildWarAction guildWarAction, string defenderDeckId, List<string> defenderKilledCards, int cardsCount, int pointsAll, NetworkContext context)
	{
		return null;
	}

	public NetworkRequestBase2<NetworkResultGuildWarGodBattleResult> RequestGuildWarGodBattleComplete(NetworkGuildWarAction guildWarAction, string defenderDeckId, int pointsAll, int altarDamageReceived, NetworkContext context)
	{
		return null;
	}

	public NetworkRequestBase2<NetworkResultGetGuildLeaderboard> RequestGetGuildLeaderboard(int week, string guildShard, NetworkContext context)
	{
		return null;
	}

	public NetworkRequestBase2<NetworkResultEmpty> RequestGuildWarChampionsUpdate(List<string> userIds, bool autoChampions, NetworkContext context)
	{
		return null;
	}

	public NetworkRequestBase2<NetworkResultEmpty> RequestGuildWarChampionUpdatePosition(int deckPosition0, int deckPosition1, int deckPosition2, int deckPositionGod0, NetworkContext context)
	{
		return null;
	}

	private UnityWebRequest CreateTimeRequest(NetworkContext networkContext)
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CSendWebRequest_003Ed__74))]
	private UniTask SendWebRequest(UnityWebRequest webRequest, CancellationToken cancellationToken)
	{
		return default;
	}
}
