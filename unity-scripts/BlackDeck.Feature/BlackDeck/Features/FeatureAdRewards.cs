using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using BlackDeck.Data;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnityEngine;

namespace BlackDeck.Features;

public class FeatureAdRewards : FeatureBase, IFeatureAdRewards, IFeature
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass102_0
	{
		public bool isSuccess;

		public bool isComplete;

		internal void _003CShowVideoAsync_003Eb__0(SourceData _, string _, bool success)
		{
		}

		internal bool _003CShowVideoAsync_003Eb__1()
		{
			return false;
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CShowActivityRewardsTimerVideo_003Ed__95 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public FeatureAdRewards _003C_003E4__this;

		public RectTransform rectTransform;

		private bool _003CisSuccess_003E5__2;

		private UniTask<DataRequestAdReward>.Awaiter _003C_003Eu__1;

		private UniTask<bool>.Awaiter _003C_003Eu__2;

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
	private struct _003CShowBattleCardResurrectVideo_003Ed__97 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public FeatureAdRewards _003C_003E4__this;

		public ConfigEnums.GameMode gameMode;

		public RectTransform rectTransform;

		private string _003Cplace_003E5__2;

		private bool _003CisSuccess_003E5__3;

		private UniTask<DataRequestAdReward>.Awaiter _003C_003Eu__1;

		private UniTask<bool>.Awaiter _003C_003Eu__2;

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
	private struct _003CShowBattlePassAdsVideo_003Ed__114 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public FeatureAdRewards _003C_003E4__this;

		public string battlePassId;

		public RectTransform rectTransform;

		public int expCount;

		private bool _003CisSuccess_003E5__2;

		private UniTask<DataBattlePassExpPurchaseRequest>.Awaiter _003C_003Eu__1;

		private UniTask<bool>.Awaiter _003C_003Eu__2;

		private UniTask<DataRequestAdReward>.Awaiter _003C_003Eu__3;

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
	private struct _003CShowBattleRewardVideo_003Ed__85 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public IConfigAdRewardsBattleRewardLoot loot;

		public FeatureAdRewards _003C_003E4__this;

		public SourceData source;

		public RectTransform rectTransform;

		private string _003Cplace_003E5__2;

		private bool _003CisSuccess_003E5__3;

		private UniTask<DataRequestAdRewardBattleRewardShowed>.Awaiter _003C_003Eu__1;

		private UniTask<bool>.Awaiter _003C_003Eu__2;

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
	private struct _003CShowEliteFreeChipTimerVideo_003Ed__92 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public FeatureAdRewards _003C_003E4__this;

		public RectTransform rectTransform;

		private bool _003CisSuccess_003E5__2;

		private UniTask<DataRequestAdReward>.Awaiter _003C_003Eu__1;

		private UniTask<bool>.Awaiter _003C_003Eu__2;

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
	private struct _003CShowLuckyBoardVideo_003Ed__90 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public FeatureAdRewards _003C_003E4__this;

		public RectTransform rectTransform;

		private bool _003CisSuccess_003E5__2;

		private UniTask<DataRequestAdReward>.Awaiter _003C_003Eu__1;

		private UniTask<bool>.Awaiter _003C_003Eu__2;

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
	private struct _003CShowShopItemVideo_003Ed__96 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public FeatureAdRewards _003C_003E4__this;

		public string packId;

		public RectTransform rectTransform;

		private bool _003CisSuccess_003E5__2;

		private UniTask<DataRequestAdReward>.Awaiter _003C_003Eu__1;

		private UniTask<bool>.Awaiter _003C_003Eu__2;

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
	private struct _003CShowSparringPitTimerVideo_003Ed__93 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public FeatureAdRewards _003C_003E4__this;

		public int slotIndex;

		public RectTransform rectTransform;

		private bool _003CisSuccess_003E5__2;

		private UniTask<DataRequestAdReward>.Awaiter _003C_003Eu__1;

		private UniTask<bool>.Awaiter _003C_003Eu__2;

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
	private struct _003CShowTempleRaidingVideo_003Ed__91 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public FeatureAdRewards _003C_003E4__this;

		public RectTransform rectTransform;

		private bool _003CisSuccess_003E5__2;

		private UniTask<DataRequestAdReward>.Awaiter _003C_003Eu__1;

		private UniTask<bool>.Awaiter _003C_003Eu__2;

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
	private struct _003CShowTowerStaminaTimerVideo_003Ed__94 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public FeatureAdRewards _003C_003E4__this;

		public RectTransform rectTransform;

		private bool _003CisSuccess_003E5__2;

		private UniTask<DataRequestAdReward>.Awaiter _003C_003Eu__1;

		private UniTask<bool>.Awaiter _003C_003Eu__2;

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
	private struct _003CShowVideoAsync_003Ed__101 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public string place;

		public FeatureAdRewards _003C_003E4__this;

		public RectTransform rectTransform;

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
	private struct _003CShowVideoAsync_003Ed__102 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public FeatureAdRewards _003C_003E4__this;

		public string place;

		public RectTransform rectTransform;

		public SourceData source;

		private _003C_003Ec__DisplayClass102_0 _003C_003E8__1;

		private DateTime _003CstartTime_003E5__2;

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

	public static ILogger Logger;

	private bool _isStamina;

	private IFeatureTimer _featureTimer;

	private IFeatureTutorial _featureTutorial;

	private IFeaturePreBattleWindows _featurePreBattleWindows;

	private IFeatureSparringPit _featureSparringPit;

	private DataFeatureRank _dataFeatureRank;

	[CompilerGenerated]
	private Action<IReadOnlyList<IDataModelItem>, IReadOnlyList<IDataModelItem>> m_OnBattleRewardShowed;

	[CompilerGenerated]
	private Action<int> m_OnNotEnoughShowed;

	[CompilerGenerated]
	private Action m_OnSummonShowed;

	[CompilerGenerated]
	private Action<bool> m_OnAdVideoAfterShowed;

	private const string AdRewardedPrefix = "ad_rewarded_";

	private string PlaceResultSummon;

	private string PlaceStaminaRefill;

	private string PlaceArenaStaminaRefill;

	private string PlaceClaimQuestLoot;

	private string PlaceNotEnoughResources;

	private string PlaceRedeal;

	private string PlaceTempleRaiding;

	private string PlaceEliteFreeChipTimer;

	private string PlaceSparringPitTimer;

	private string PlaceTreasureTowerTimer;

	private string PlaceActivityRewardsTimer;

	private string PlaceBattleResurrectCard;

	private string PlaceLuckyBoard;

	private string PlaceBattlePass;

	private string PlaceCampaignReviveCard;

	private const string NotEnoughResourcesCategory = "NotEnoughResourcesDefault";

	private bool _isAdsSkipEnabled;

	private UniTask _adRewardSummonShowedTask;

	private string PlaceSummon => null;

	public event Action<IReadOnlyList<IDataModelItem>, IReadOnlyList<IDataModelItem>> OnBattleRewardShowed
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

	public event Action<int> OnNotEnoughShowed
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

	public event Action OnSummonShowed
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

	public event Action<bool> OnAdVideoAfterShowed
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

	private void InvokeOnStageWinShowed(IEventBase eventBase)
	{
	}

	private void InvokeOnNotEnoughShowed(IEventBase eventBase)
	{
	}

	private void InvokeOnSummonShowed()
	{
	}

	public string GetSummonPlace(bool isResultSummon)
	{
		return null;
	}

	public string GetClaimQuestLootPlacement()
	{
		return null;
	}

	public string GetBattleRewardPlace(string place, bool isWin)
	{
		return null;
	}

	public string GetEliteFreeChipPlace()
	{
		return null;
	}

	public string GetSparringPitPlace()
	{
		return null;
	}

	public string GetTreasureTowerPlace()
	{
		return null;
	}

	public string GetActivityRewardsPlace()
	{
		return null;
	}

	public string GetBattleResurrectPlace()
	{
		return null;
	}

	public string GetLuckyBoardPlace()
	{
		return null;
	}

	public string GetBattlePassPlace()
	{
		return null;
	}

	public string GetCampaignReviveCardPlace()
	{
		return null;
	}

	public string GetPlaceNotEnoughResources()
	{
		return null;
	}

	public bool IsBattleRewardVideo(string partPlace, bool isWin)
	{
		return false;
	}

	private IReadOnlyList<IConfigAdRewardsBattleRewardLoot> FindBattleRewardPlaceCategory(string place)
	{
		return null;
	}

	public IReadOnlyList<IConfigAdRewardsBattleRewardLoot> GetBattleRewardLoot(string place, bool isWin)
	{
		return null;
	}

	public IReadOnlyList<IConfigAdRewardsBattleRewardLoot> GetNotEnoughResourcesReward()
	{
		return null;
	}

	public IDataModelItem GetBattleReward(IConfigAdRewardsBattleRewardLoot loot, int seed)
	{
		return null;
	}

	public bool IsNotEnoughVideo(bool isStamina)
	{
		return false;
	}

	public bool IsQuestVideo()
	{
		return false;
	}

	public bool IsLuckyBoardVideoAvailable()
	{
		return false;
	}

	public bool IsEliteFreeChipTimerVideoAvailable()
	{
		return false;
	}

	public bool IsSparringPitTimerVideoAvailable()
	{
		return false;
	}

	public bool IsTowerStaminaTimerVideoAvailable()
	{
		return false;
	}

	public bool IsActivityRewardsTimerVideoAvailable()
	{
		return false;
	}

	public bool IsShopItemVideoAvailable(string packId)
	{
		return false;
	}

	public bool IsTempleRaidingVideoAvailable()
	{
		return false;
	}

	public int GetTempleRaidingVideoCount()
	{
		return 0;
	}

	public int GetEliteFreeChipTimerVideoCount()
	{
		return 0;
	}

	public int GetSparringPitTimerVideoCount()
	{
		return 0;
	}

	public int GetTowerStaminaTimerVideoCount()
	{
		return 0;
	}

	public int GetActivityRewardsTimerVideoCount()
	{
		return 0;
	}

	public int GetNotEnoughVideoCount(bool isStamina)
	{
		return 0;
	}

	public int GetShopItemVideoCount(string packId)
	{
		return 0;
	}

	public TimeSpan GetShopItemVideoNextIn(string packId)
	{
		return default;
	}

	public int GetBattleCardResurrectVideoCount(ConfigEnums.GameMode gameMode)
	{
		return 0;
	}

	public TimeSpan GetEliteFreeChipTimerReward()
	{
		return default;
	}

	public TimeSpan GetSparringPitTimerReward()
	{
		return default;
	}

	public TimeSpan GetTowerStaminaTimerReward()
	{
		return default;
	}

	public bool IsSummonVideo(out bool isAvailable, bool isResultSummon)
	{
		isAvailable = default;
		return false;
	}

	public bool IsNotEnoughResourcesVideo(out bool isAvailable)
	{
		isAvailable = default;
		return false;
	}

	[AsyncStateMachine(typeof(_003CShowBattleRewardVideo_003Ed__85))]
	public UniTask<bool> ShowBattleRewardVideo(RectTransform rectTransform, IConfigAdRewardsBattleRewardLoot loot, SourceData source)
	{
		return default;
	}

	public void SkipBattleRewardVideo(SourceData source, IConfigAdRewardsBattleRewardLoot loot)
	{
	}

	public void ShowNotEnoughVideo(RectTransform rectTransform, bool isStamina)
	{
	}

	public int GetNotEnoughRefillAmount(bool isStamina)
	{
		return 0;
	}

	public void ShowQuestVideo(RectTransform rectTransform, string missionId)
	{
	}

	[AsyncStateMachine(typeof(_003CShowLuckyBoardVideo_003Ed__90))]
	public UniTask<bool> ShowLuckyBoardVideo(RectTransform rectTransform)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CShowTempleRaidingVideo_003Ed__91))]
	public UniTask<bool> ShowTempleRaidingVideo(RectTransform rectTransform)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CShowEliteFreeChipTimerVideo_003Ed__92))]
	public UniTask<bool> ShowEliteFreeChipTimerVideo(RectTransform rectTransform)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CShowSparringPitTimerVideo_003Ed__93))]
	public UniTask<bool> ShowSparringPitTimerVideo(int slotIndex, RectTransform rectTransform)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CShowTowerStaminaTimerVideo_003Ed__94))]
	public UniTask<bool> ShowTowerStaminaTimerVideo(RectTransform rectTransform)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CShowActivityRewardsTimerVideo_003Ed__95))]
	public UniTask<bool> ShowActivityRewardsTimerVideo(RectTransform rectTransform)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CShowShopItemVideo_003Ed__96))]
	public UniTask<bool> ShowShopItemVideo(string packId, RectTransform rectTransform)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CShowBattleCardResurrectVideo_003Ed__97))]
	public UniTask<bool> ShowBattleCardResurrectVideo(ConfigEnums.GameMode gameMode, RectTransform rectTransform)
	{
		return default;
	}

	public void ShowSummonVideo(RectTransform rectTransform, bool isResultSummon)
	{
	}

	public void EnableAdsSkip(bool isEnable)
	{
	}

	private bool IsAvailableVideo(string place)
	{
		return false;
	}

	[AsyncStateMachine(typeof(_003CShowVideoAsync_003Ed__101))]
	private UniTask<bool> ShowVideoAsync(RectTransform rectTransform, string place)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CShowVideoAsync_003Ed__102))]
	private UniTask<bool> ShowVideoAsync(RectTransform rectTransform, SourceData source, string place)
	{
		return default;
	}

	private void ShowVideo(RectTransform rectTransform, SourceData source, string place, Action<SourceData, string, bool> onCloseCallback)
	{
	}

	private void OnNotEnoughVideoShowed(SourceData source, string place, bool isShowed)
	{
	}

	private void OnSummonVideoShowed(SourceData source, string place, bool isShowed)
	{
	}

	private void OnAdVideoShowed(SourceData source, string place, bool isShowed)
	{
	}

	public bool IsRedealBattleCardsVideo(ConfigEnums.GameMode gameMode)
	{
		return false;
	}

	public void ShowRedealBattleCardsVideo(ConfigEnums.GameMode gameMode, RectTransform rectTransform)
	{
	}

	public string GetRedealPlace(ConfigEnums.GameMode gameMode)
	{
		return null;
	}

	public bool IsAdTicketLock()
	{
		return false;
	}

	public bool IsAdTicketAvailable()
	{
		return false;
	}

	public bool IsBattlePassVideoAvailable(string eventId)
	{
		return false;
	}

	public TimeSpan GetNextBattlePassVideo(string eventId)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CShowBattlePassAdsVideo_003Ed__114))]
	public UniTask<bool> ShowBattlePassAdsVideo(RectTransform rectTransform, string battlePassId, int expCount)
	{
		return default;
	}

	private int GetAdTicketCount()
	{
		return 0;
	}

	private bool IsAdRewardAvailable(string place)
	{
		return false;
	}

	private int GetAvailableVideoCount(string place)
	{
		return 0;
	}

	private TimeSpan GetTempleRaidingVideoCooldown()
	{
		return default;
	}

	public TimeSpan GetTimerReward(string place)
	{
		return default;
	}

	private bool IsAdBlockDataStatistic()
	{
		return false;
	}

	private UniTask<DataRequestAdReward> SendActivityRewardsTimerRequest(bool isSkipTicket)
	{
		return default;
	}

	private UniTask<DataRequestAdReward> SendTowerStaminaTimerRequest(bool isSkipTicket)
	{
		return default;
	}

	private UniTask<DataRequestAdReward> SendSparringPitTimerRequest(int slotIndex, bool isSkipTicket)
	{
		return default;
	}

	private UniTask<DataRequestAdReward> SendEliteFreeChipTimerRequest(bool isSkipTicket)
	{
		return default;
	}

	private UniTask<DataRequestAdReward> SendLuckyBoardRequest(bool isSkipTicket)
	{
		return default;
	}

	private UniTask<DataRequestAdReward> SendShopItemRequest(string packId, bool isSkipTicket)
	{
		return default;
	}

	private UniTask<DataRequestAdReward> SendBattleCardResurrectRequest(string place, bool isSkipTicket)
	{
		return default;
	}

	private UniTask<DataRequestAdReward> SendBattlePassRequest()
	{
		return default;
	}

	private UniTask<DataRequestAdReward> SendTempleRaidingRequest(bool isSkipTicket)
	{
		return default;
	}

	private string GetBattlePlace(ConfigEnums.GameMode gameMode, string place)
	{
		return null;
	}
}
