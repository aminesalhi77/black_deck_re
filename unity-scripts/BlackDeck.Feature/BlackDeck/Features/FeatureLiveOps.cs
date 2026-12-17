using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using BlackDeck.Data;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using JetBrains.Annotations;
using UnityEngine;

namespace BlackDeck.Features;

[UsedImplicitly]
public class FeatureLiveOps : FeatureBase, IFeatureLiveOps, IFeature
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CAsyncStartedPopUpShowed_003Ed__62 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CancellationToken token;

		public FeatureLiveOps _003C_003E4__this;

		public string id;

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
	private struct _003CCheckToClaimSummonGuaranteedCard_003Ed__93 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureLiveOps _003C_003E4__this;

		public CancellationToken token;

		private IEnumerator<KeyValuePair<string, IDataModelLiveOps>> _003C_003E7__wrap1;

		private IConfigLiveOpsEvent _003CliveOpsConfig_003E5__3;

		private SummonLiveOpsClaimRewardRequest _003Crequest_003E5__4;

		private UniTask<SummonLiveOpsClaimRewardRequest>.Awaiter _003C_003Eu__1;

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
	private struct _003CEndedPopUpClaimRewards_003Ed__63 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public string id;

		public CancellationToken token;

		public FeatureLiveOps _003C_003E4__this;

		private UniTask<DataRequestLiveOpsEndedPopup>.Awaiter _003C_003Eu__1;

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
	private struct _003CEndedPopUpEmptyRewards_003Ed__64 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureLiveOps _003C_003E4__this;

		public string id;

		private UniTask<DataRequestLiveOpsEndedEmptyPopup>.Awaiter _003C_003Eu__1;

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
	private struct _003COnLiveOpsEndedAsync_003Ed__43 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureLiveOps _003C_003E4__this;

		public IDataEventLiveOpsEnded eventLiveOpsEnded;

		public CancellationToken token;

		private int _003Cposition_003E5__2;

		private int _003Cpoints_003E5__3;

		private IConfigLiveOpsEvent _003CeventConfig_003E5__4;

		private bool _003CisDefaultPurchased_003E5__5;

		private UniTask<bool>.Awaiter _003C_003Eu__1;

		private UniTask<DataRequestLiveOpsEnd>.Awaiter _003C_003Eu__2;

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
	private struct _003CTryUpdateLeaderboard_003Ed__99 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public CancellationToken token;

		public FeatureLiveOps _003C_003E4__this;

		public string liveOpsId;

		public bool isLocalBoard;

		private UniTask<bool>.Awaiter _003C_003Eu__1;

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
	private struct _003CUpdateLeaderboard_003Ed__100 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public CancellationToken token;

		public bool isLocalBoard;

		public string liveOpsId;

		public bool wasEnded;

		public FeatureLiveOps _003C_003E4__this;

		private bool _003CisSuccess_003E5__2;

		private Dictionary<string, List<ILiveOpsEntity>> _003CentriesByEventId_003E5__3;

		private UniTask<DataLiveOpsRequest>.Awaiter _003C_003Eu__1;

		private UniTask<BlackDeck.Network.NetworkRequestBase2<NetworkResultLiveOps>>.Awaiter _003C_003Eu__2;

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

	[CompilerGenerated]
	private Action m_OnLiveOpsRefresh;

	[CompilerGenerated]
	private Action<string> m_OnLiveOpsStatusChanged;

	[CompilerGenerated]
	private Action<string> m_OnLiveOpsScoreChanged;

	private readonly Dictionary<string, List<ILiveOpsEntity>> _entries;

	private readonly Dictionary<string, int> _liveOpsGroups;

	private readonly HashSet<string> _endedLiveOpsIds;

	private IFeatureTimer _featureTimer;

	private IFeatureDecks _featureDecks;

	private IFeatureArena _featureArena;

	private IFeatureResources _featureResources;

	private IFeaturePlayer _featurePlayer;

	private IFeatureSubscribe _featureSubscribe;

	private IFeatureBattlePass _featureBattlePass;

	private IFeatureCardCollection _featureCardCollection;

	private IFeatureShopPacks _featureShopPacks;

	private IFeatureTrophyRoad _featureTrophyRoad;

	private IFeatureSeason _featureSeason;

	private IFeatureSummon _featureSummon;

	private IFeatureIAP _featureIAP;

	private ILocalization _localization;

	private DataFeatureLiveOps _dataFeatureLiveOps;

	private DataFeatureRank _dataFeatureRank;

	private const int FREQUENTLY_UPDATE_SECONDS_THRESHOLD = 120;

	private const int UPDATE_LEADERBOARD_DELAY = 5000;

	private const int UPDATE_LOCAL_LEADERBOARD_DELAY = 1000;

	private UniTask _updateLeaderboardDelayTask;

	private const string LocalizeKey = "Windows.Event.";

	public bool IsLocked => false;

	public IReadOnlyDictionary<string, List<IDataModelMission>> LiveOpsMissions => null;

	public event Action OnLiveOpsRefresh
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

	public event Action<string> OnLiveOpsStatusChanged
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

	public event Action<string> OnLiveOpsScoreChanged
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

	private void OnInvokeLiveOpsScoreChanged(IEventBase eventBase)
	{
	}

	private void OnInvokeLiveOpsRefresh(IEventBase eventBase)
	{
	}

	private void OnInvokeLiveOpsStatusChanged(IEventBase eventBase)
	{
	}

	private void OnLiveOpsEnded(IEventBase eventBase)
	{
	}

	[AsyncStateMachine(typeof(_003COnLiveOpsEndedAsync_003Ed__43))]
	private UniTask OnLiveOpsEndedAsync(IDataEventLiveOpsEnded eventLiveOpsEnded, CancellationToken token)
	{
		return default;
	}

	public IConfigLiveOpsEvent GetEventConfig(string eventId)
	{
		return null;
	}

	public IConfigLiveOpsGroup GetEventGroup(string eventId)
	{
		return null;
	}

	public IReadOnlyList<string?>? GetLiveOpsIdsByGroupId(string? groupId)
	{
		return null;
	}

	public IConfigLiveOpsEvent? GetActiveLiveOpsEventByType(ConfigEnums.LiveOpsEventType eventType)
	{
		return null;
	}

	public IEnumerable<IConfigLiveOpsEvent> GetActiveLiveOpsEventsByType(ConfigEnums.LiveOpsEventType eventType)
	{
		return null;
	}

	public IConfigLiveOpsEvent GetActiveBattlePassEvent()
	{
		return null;
	}

	public bool IsAvailableEvent(string eventId)
	{
		return false;
	}

	public bool IsEventActiveAndAvailable(string eventId)
	{
		return false;
	}

	public LiveOpsStatus GetLiveOpsStatus(string id)
	{
		return LiveOpsStatus.None;
	}

	public ConfigEnums.LiveOpsEventType GetLiveOpsEventType(string id)
	{
		return ConfigEnums.LiveOpsEventType.None;
	}

	public bool IsGodsEvent(string id)
	{
		return false;
	}

	public DateTime GetEventEndTime(IConfigLiveOpsEvent? eventConfig)
	{
		return default;
	}

	public DateTime GetEventEndTime(string eventId)
	{
		return default;
	}

	public string GetLastTime(string id)
	{
		return null;
	}

	public string GetListSpriteName(string id)
	{
		return null;
	}

	public string GetPopupSpriteName(string id)
	{
		return null;
	}

	public string GetLocalizationKey(string id)
	{
		return null;
	}

	public void StartedPopUpShowed(string id)
	{
	}

	[AsyncStateMachine(typeof(_003CAsyncStartedPopUpShowed_003Ed__62))]
	private UniTask AsyncStartedPopUpShowed(string id, CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CEndedPopUpClaimRewards_003Ed__63))]
	public UniTask EndedPopUpClaimRewards(string id, CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CEndedPopUpEmptyRewards_003Ed__64))]
	public UniTask EndedPopUpEmptyRewards(string id, CancellationToken token)
	{
		return default;
	}

	public string GetLiveOpsLabel1(string id)
	{
		return null;
	}

	public string GetLiveOpsLabel2(string id)
	{
		return null;
	}

	public string GetLiveOpsDescription(string id)
	{
		return null;
	}

	public string GetLiveOpsAnnouncementTitle(string id)
	{
		return null;
	}

	public int GetLeaderboardPosition(string id)
	{
		return 0;
	}

	public IReadOnlyList<IDataModelItem> GetAllRewards(string id)
	{
		return null;
	}

	public void GoToEvent(string id)
	{
	}

	public void OpenLiveOpsShop(IConfigLiveOpsEvent eventConfig)
	{
	}

	public IConfigLiveOpsEvent GetShopEventConfig(IConfigLiveOpsEvent eventConfig)
	{
		return null;
	}

	public IReadOnlyList<IConfigLiveOpsGroup> GetLiveOpsGroups()
	{
		return null;
	}

	public string GetEventIconName()
	{
		return null;
	}

	public bool IsEventGroupActiveAndUnlocked(string? groupId)
	{
		return false;
	}

	public bool IsEventGroupActiveAndUnlocked(IConfigLiveOpsGroup? group)
	{
		return false;
	}

	public bool IsRegularGroup(IConfigLiveOpsGroup? group)
	{
		return false;
	}

	public string GetLiveOpsPointsIcon(string id)
	{
		return null;
	}

	public Color GetBackListImageColor(string id)
	{
		return default;
	}

	public int GetEventAlertCount(string eventId)
	{
		return 0;
	}

	public int GetAlertCount()
	{
		return 0;
	}

	public int GetGroupAlertCount(string groupId)
	{
		return 0;
	}

	public IReadOnlyList<IDataModelMission> GetLiveOpsMissionsByType(string id, DataTypes.MissionType missionType)
	{
		return null;
	}

	public string GetPostLeaderboardTime(string id)
	{
		return null;
	}

	public string GetAnnouncementTime(string id)
	{
		return null;
	}

	public LiveOpsLockStatus GetLiveOpsLockStatus(string id)
	{
		return LiveOpsLockStatus.Unlock;
	}

	public void DisableNewAlert(string eventId)
	{
	}

	public void DisableAnnouncedAlert(string eventId)
	{
	}

	public bool NeedSyncDataFrequently()
	{
		return false;
	}

	public IConfigLiveOpsLeaderboard GetLeaderboardLoot(IReadOnlyList<IConfigLiveOpsLeaderboard> liveOpsLeaderboardsConfig, int position)
	{
		return null;
	}

	public string GetActiveSummonLiveOps(string summonType, ConfigEnums.LiveOpsEventType type)
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CCheckToClaimSummonGuaranteedCard_003Ed__93))]
	public UniTask CheckToClaimSummonGuaranteedCard(CancellationToken token)
	{
		return default;
	}

	public IDataModelItem GetReward(string eventId)
	{
		return null;
	}

	public int GetPoints(string eventId)
	{
		return 0;
	}

	public long GetUpdateTime(string eventId)
	{
		return 0L;
	}

	public (ConfigEnums.LiveOpsEventType, string) GetMainMenuSummonAlertStatus()
	{
		return default;
	}

	public (ConfigEnums.LiveOpsEventType, string) GetAlertStatus(string summonType)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CTryUpdateLeaderboard_003Ed__99))]
	public UniTask<bool> TryUpdateLeaderboard(string liveOpsId, bool isLocalBoard, CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CUpdateLeaderboard_003Ed__100))]
	public UniTask<bool> UpdateLeaderboard(string liveOpsId, bool isLocalBoard, CancellationToken token, bool wasEnded = false)
	{
		return default;
	}

	public IReadOnlyList<ILiveOpsEntity> GetLeaderboardEntries(string liveOpsId)
	{
		return null;
	}

	public ILiveOpsEntity GetSelfLeaderboardEntry(string id)
	{
		return null;
	}

	public int GetLiveOpsLeaderboardGroup(string id)
	{
		return 0;
	}

	public void OpenStartedPopUp(string id, bool iiShowedCheaterDetected)
	{
	}

	public bool TryGetLiveOpsCurrency(string groupId, out ConfigEnums.ResourceType currency)
	{
		currency = default;
		return false;
	}

	private bool IsLockedByNewbieFeature(IConfigLiveOpsEvent checkConfig)
	{
		return false;
	}

	public IEnumerable<IConfigLiveOpsEvent> GetActiveLiveOpsEvents(Func<IConfigLiveOpsEvent, bool> condition)
	{
		return null;
	}

	public IEnumerable<IConfigLiveOpsEvent> GetLiveOpsEventsByCondition(Func<IConfigLiveOpsEvent, bool> condition)
	{
		return null;
	}

	private IEnumerable<ILiveOpsEntity> SortEntries(IEnumerable<ILiveOpsEntity> entries)
	{
		return null;
	}

	private DateTime GetShopRefreshTime(string eventId)
	{
		return default;
	}

	private int GetShopAlert(IConfigLiveOpsEvent? liveOpsConfig)
	{
		return 0;
	}

	private int GetFeaturedSummonAlert(IConfigLiveOpsEvent liveOpsConfig)
	{
		return 0;
	}

	private bool IsNeedAnnouncementLetter(string eventId)
	{
		return false;
	}
}
