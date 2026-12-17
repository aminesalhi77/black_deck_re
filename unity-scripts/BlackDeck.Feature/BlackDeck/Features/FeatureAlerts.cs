using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using BlackDeck.Data;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace BlackDeck.Features;

public class FeatureAlerts : FeatureBase, IFeatureAlerts, IFeature
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003COnPlayerRankChangedAsync_003Ed__32 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureAlerts _003C_003E4__this;

		public int rank;

		public CancellationToken token;

		private int _003Ci_003E5__2;

		private ConfigEnums.LockFeature _003ClockFeature_003E5__3;

		private bool _003CisFeatureLock_003E5__4;

		private UniTask<DataRequestSetNewFeatureState>.Awaiter _003C_003Eu__1;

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
	private Action m_OnChanged;

	private bool _isDirty;

	private readonly Dictionary<AlertType, int> _alertCounters;

	private readonly Dictionary<string, int> _alertCountersByStringId;

	private IFeatureCardCollection _featureCardCollection;

	private IFeatureTownHall _featureTownHall;

	private IFeatureGuilds _featureGuilds;

	private IFeatureGuildChat _featureGuildChat;

	private IFeatureArena _featureArena;

	private IFeatureGods _featureGods;

	private IFeaturePlayer _featurePlayer;

	private IFeatureMissions _featureMissions;

	private IFeatureGuildBoss _featureGuildBoss;

	private IFeatureGuildWar _featureGuildWar;

	private IFeatureFragmentSummon _featureFragmentSummon;

	private IFeatureCodex _featureCodex;

	private IFeatureBattlePass _featureBattlePass;

	private IFeatureCardClasses _featureCardClasses;

	private IFeatureCardLevelCap _featureCardLevelCap;

	private IFeatureCardConverter _featureCardConverter;

	private IFeatureShopPacks _featureShopPacks;

	private IFeatureLiveOps _featureLiveOps;

	private IFeatureDungeons _featureDungeons;

	private DataFeatureRank _dataFeatureRank;

	public event Action OnChanged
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

	private void Setup()
	{
	}

	private void EventResourceChanged(IEventBase eventBase)
	{
	}

	private void OnCompleteMiniGames(bool isVictory)
	{
	}

	private void OnPlayerRankChanged(int rank)
	{
	}

	[AsyncStateMachine(typeof(_003COnPlayerRankChangedAsync_003Ed__32))]
	private UniTask OnPlayerRankChangedAsync(int rank, CancellationToken token)
	{
		return default;
	}

	public int GetAlertCount(AlertType alertType)
	{
		return 0;
	}

	public void OnGuildAnnouncementChanged(string message)
	{
	}

	public int GetAlertCount(string alertName)
	{
		return 0;
	}

	public void UpdateAlert()
	{
	}

	public void OpenFeature(ConfigEnums.LockFeature lockFeature)
	{
	}

	public void OnSummonPanelTap(AlertType alertType)
	{
	}

	private void SetCounter(AlertType alertType, int count)
	{
	}

	private void Validate()
	{
	}

	private void ShopPackChanged()
	{
	}

	private void ShopBankChanged()
	{
	}

	private void ShopGemsChanged()
	{
	}

	private void ShopTabOffersChanged()
	{
	}

	private void UpdateCardsCounter()
	{
	}

	private void UpdateSummonCounter()
	{
	}

	private void UpdateGodsSummonCounter()
	{
	}

	private void UpdateGodsDeckBuilderCounter()
	{
	}

	private void UpdateArenaCounter()
	{
	}

	private void UpdateQuestsCounter()
	{
	}

	private void UpdateChallengesCounter()
	{
	}

	private void UpdateMissionsCounter()
	{
	}

	private void UpdateGrowthFundCampaignCounter()
	{
	}

	private void UpdateGrowthFundRankCounter()
	{
	}

	private void UpdateGrowthFundTowerCounter()
	{
	}

	private void UpdateGrowthFundDailyReward()
	{
	}

	private void UpdateGrowthFundCounter(DataTypes.OfferDisplayArea displayArea, AlertType alertType)
	{
	}

	private void UpdateGuildQuestsCounter()
	{
	}

	private void UpdateRewardsCounter()
	{
	}

	private void UpdateTownHallCardClassesCounter()
	{
	}

	private void UpdateTownHallCardLevelCounter()
	{
	}

	private void UpdateTownHallCounter()
	{
	}

	private void UpdateTowerCounter()
	{
	}

	private void UpdateMarketCounter()
	{
	}

	private void GemMineChanged()
	{
	}

	private void SparringPitChanged()
	{
	}

	private void TownHallFactionsChanged()
	{
	}

	private void FuseChanged()
	{
	}

	private void FragmentSummonChanged()
	{
	}

	private void DungeonsChanged()
	{
	}

	private void MailChanged()
	{
	}

	private void LiveOpsChanged()
	{
	}

	private void BattlePuzzleChanged()
	{
	}

	private void WheelOfFortuneChanged()
	{
	}

	private void GuildsChanged()
	{
	}

	private void UpdateGuildShopAlert()
	{
	}

	private void UpdateGuildBossAlert()
	{
	}

	private void UpdateGuildChatAlert()
	{
	}

	private void UpdateGuildChatUnreadAlert()
	{
	}

	private int UpdateGuildWarsNewWarAlert()
	{
		return 0;
	}

	private int UpdateGuildWarsNextDefenseAlert()
	{
		return 0;
	}

	private void UpdateGuildWarsRewardsAlert()
	{
	}

	private void UpdateCodexCardsCounter()
	{
	}

	private void UpdateCodexCardsRewardsCounter()
	{
	}

	private void UpdateCodexProgressRewardsCounter()
	{
	}

	private void UpdateBattlePassCounter()
	{
	}

	private void UpdateBattlePassTournamentAlert()
	{
	}

	private void UpdateFoodConverterAlert()
	{
	}

	private void TimerUpdatedHandler()
	{
	}

	private void SupportMessageChanged()
	{
	}

	private void ShopAlertChanged()
	{
	}
}
