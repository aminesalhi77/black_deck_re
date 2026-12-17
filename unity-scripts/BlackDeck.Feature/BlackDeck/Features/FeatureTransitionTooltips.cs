using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using BlackDeck.Data;
using BlackDeck.UI;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace BlackDeck.Features;

public class FeatureTransitionTooltips : FeatureBase, IFeatureTransitionTooltips, IFeature
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CSendStatistics_003Ed__61 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CancellationToken token;

		public string key;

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

	private IFeaturePreBattleWindows _featurePreBattleWindows;

	private IFeatureAdRewards _featureAdRewards;

	private IFeatureGuilds _featureGuilds;

	private IFeaturePlayer _featurePlayer;

	private IFeatureGuildWar _featureGuildWar;

	private IFeatureArena _featureArena;

	private IFeatureBattlePass _featureBattlePass;

	private IFeatureBattle _featureBattle;

	private IFeatureEquipmentCollection _featureEquipmentCollection;

	private IFeatureOffers _featureOffers;

	private IFeatureShopPacks _featureShopPacks;

	private IFeatureLiveOps _featureLiveOps;

	private IFeatureDungeons _featureDungeons;

	private IFeatureSummon _featureSummon;

	private DataFeatureRank _dataFeatureRank;

	private readonly Dictionary<string, UniversalShopInfo> _universalShopMap;

	public override void OnInitialized()
	{
	}

	public void SetTransitionTooltipsWindows(ITransitionTooltipsWindow iwindow, ConfigEnums.ResourceType? resourceType, MissionTrigger? missionTrigger, string equipmentSet, string places, IConfigCard card, string shopCategory, string convertCategory, string? softCurrency, IConfigCardSkin? configCardSkin)
	{
	}

	private void SetupCardSkin(TransitionTooltipsWindow window, IConfigCardSkin configCardSkin)
	{
	}

	private bool ShouldShowUniversalShopForSkin(string shopId, IConfigCardSkin skin)
	{
		return false;
	}

	private void AddShop(TransitionTooltipsWindow window, ConfigEnums.ShopTabs tabs = ConfigEnums.ShopTabs.Bank, string packId = "")
	{
	}

	private void AddUniversalLiveOpsEventsShop(TransitionTooltipsWindow window, IConfigLiveOpsEvent eventConfig)
	{
	}

	private void AddUniversalShop(TransitionTooltipsWindow window, string shopId, Func<DateTime>? getRefreshTime)
	{
	}

	private UniversalShopInfo GetUniversalShopInfo(string shopId)
	{
		return null;
	}

	private void AddBattlePass(TransitionTooltipsWindow window)
	{
	}

	private void AddDeckBuilder(TransitionTooltipsWindow window)
	{
	}

	private void AddQuests(TransitionTooltipsWindow window, int tabIndex = 0)
	{
	}

	private void AddMissions(TransitionTooltipsWindow window)
	{
	}

	private void AddChallenges(TransitionTooltipsWindow window, int tabIndex = 0)
	{
	}

	private void AddSummon(TransitionTooltipsWindow window)
	{
	}

	private void AddSummonRegular(TransitionTooltipsWindow window)
	{
	}

	private void AddSummonElite(TransitionTooltipsWindow window)
	{
	}

	private void AddSummonHero(TransitionTooltipsWindow window)
	{
	}

	private void AddSummonPremium(TransitionTooltipsWindow window)
	{
	}

	private void AddSummonFragment(TransitionTooltipsWindow window)
	{
	}

	private void AddSummonGods(TransitionTooltipsWindow window)
	{
	}

	private void AddCampaign(TransitionTooltipsWindow window, string param = null)
	{
	}

	private void AddArena(TransitionTooltipsWindow window, string param = null)
	{
	}

	private void AddTower(TransitionTooltipsWindow window, bool isShowLocked = false)
	{
	}

	private void AddDungeons(TransitionTooltipsWindow window)
	{
	}

	private void AddDungeon(TransitionTooltipsWindow window, string id)
	{
	}

	private void AddMarket(TransitionTooltipsWindow window)
	{
	}

	private void AddForge(TransitionTooltipsWindow window)
	{
	}

	private void AddAds(TransitionTooltipsWindow window)
	{
	}

	private void AddGodsDeckBuilder(TransitionTooltipsWindow window)
	{
	}

	private void AddGuildShop(TransitionTooltipsWindow window, ConfigEnums.ResourceType? resource = null, bool isEquipment = false, IConfigCard? configCard = null, bool isAnyCard = false, IConfigCardSkin? configCardSkin = null)
	{
	}

	private void AddTownHall(TransitionTooltipsWindow window)
	{
	}

	private void AddSettings(TransitionTooltipsWindow window)
	{
	}

	private void AddPlayerInfo(TransitionTooltipsWindow window)
	{
	}

	private bool CheckItem(IReadOnlyList<IDataModelItem> loot, Func<IDataModelItem, bool> condition)
	{
		return false;
	}

	private bool CheckResourceType(IReadOnlyList<IDataModelItem> loot, ConfigEnums.ResourceType resourceType)
	{
		return false;
	}

	private bool CheckEquipment(IReadOnlyList<IDataModelItem> loot)
	{
		return false;
	}

	private bool CheckCard(IReadOnlyList<IDataModelItem> loot, IConfigCard card)
	{
		return false;
	}

	private bool CheckAnyCard(IReadOnlyList<IDataModelItem> loot)
	{
		return false;
	}

	private bool CheckConfigCardSkin(IReadOnlyList<IDataModelItem> loot, IConfigCardSkin configCardSkin)
	{
		return false;
	}

	private void AddGuildQuests(TransitionTooltipsWindow window)
	{
	}

	private void AddGuildBoss(TransitionTooltipsWindow window)
	{
	}

	private void AddGuildWars(TransitionTooltipsWindow window)
	{
	}

	private void AddLiveOps(TransitionTooltipsWindow window)
	{
	}

	private void AddFactionDungeons(TransitionTooltipsWindow window)
	{
	}

	public void CheckStatistics(ConfigEnums.ResourceType? resourceType)
	{
	}

	[AsyncStateMachine(typeof(_003CSendStatistics_003Ed__61))]
	private UniTask SendStatistics(string key, CancellationToken token)
	{
		return default;
	}

	public void Go(string target, string param = null)
	{
	}

	private void HideAllOtherWindows(IBaseWindow baseWindow)
	{
	}

	private void HideWithBattleWindow(Action callback)
	{
	}

	private void AddGuildsItem(TransitionTooltipsWindow window)
	{
	}

	private void AddGuildChat(TransitionTooltipsWindow window)
	{
	}

	private bool IsUniversalFactionDungeonShopLocked()
	{
		return false;
	}

	private bool IsUniversalArenaShopLocked()
	{
		return false;
	}

	private bool IsGuildsShopLocked()
	{
		return false;
	}

	private bool IsLiveOpsLocked()
	{
		return false;
	}

	private bool IsMatchingGuildShopItem(ConfigEnums.ResourceType? resource = null, bool isEquipment = false, IConfigCard? configCard = null, bool isAnyCard = false, IConfigCardSkin? configCardSkin = null)
	{
		return false;
	}

	public void OpenGuildFeatureWindow<T>(string poolTag, WindowData data = null, Func<IBaseWindow, bool>? condition = null) where T : notnull, IBaseWindow
	{
	}
}
