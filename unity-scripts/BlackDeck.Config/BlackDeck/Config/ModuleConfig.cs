using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Core5;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnityEngine;

namespace BlackDeck.Config;

internal class ModuleConfig : MonoBehaviour, IConfig, IModule
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CInitialize_003Ed__147 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ModuleConfig _003C_003E4__this;

		public IDictionary<string, Entity> entityData;

		private UniTask<GlobalConfig>.Awaiter _003C_003Eu__1;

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
	private struct _003CParseGlobalConfig_003Ed__148 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<GlobalConfig> _003C_003Et__builder;

		public IDictionary<string, Entity> entityData;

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

	private static ILogger? _logger;

	private IConfigGlobal? _globalConfig;

	private Func<bool> _isLoadFunc;

	[CompilerGenerated]
	private Action m_OnInitialized;

	private static readonly ConfigEnums.ResourceType[] ResourceOrderList;

	private readonly Dictionary<ConfigEnums.ResourceType, int> _resourceOrderDictionary;

	private readonly Dictionary<string, int> _cardUnitsOrderDictionary;

	private readonly Dictionary<string, int> _cardHeroesOrderDictionary;

	private readonly Dictionary<string, int> _equipmentSetsOrderDictionary;

	private readonly Dictionary<string, int> _lootPackagesOrderDictionary;

	public IReadOnlyList<IConfigTutorialStage> TutorialStages => null;

	public IConfigMain Main => null;

	public IConfigAI AI => null;

	public IConfigDailyRewards DailyRewards => null;

	public IConfigActivityRewards ActivityRewards => null;

	public IConfigDailyEvents Events => null;

	public IConfigLoot Loot => null;

	public IConfigOffersData Offers => null;

	public IConfigPVP PVP => null;

	public IConfigShopPacks ShopPacks => null;

	public IConfigSummon Summon => null;

	public IConfigCardUpgrade CardUpgrade => null;

	public IConfigGodsUpgrade GodsUpgrade => null;

	public IConfigGodsUpgrade AltarsUpgrade => null;

	public IConfigConverter Converter => null;

	public IConfigRankLocks RankLocks => null;

	public IConfigMiniGames MiniGames => null;

	public IConfigGodsSummon GodsSummon => null;

	public IConfigDataSegments SegmentsConfig => null;

	public IConfigEquipment ConfigEquipment => null;

	public ILootPackages LootPackages => null;

	public IConfigGameData GameData => null;

	public IConfigAbilities Abilities => null;

	public IConfigTags Tags => null;

	public IConfigTribes Tribes => null;

	public IConfigCards Heroes => null;

	public IConfigCards Units => null;

	public IConfigCards GodCards => null;

	public IConfigCards AltarCards => null;

	public IConfigTownHall TownHall => null;

	public IPassiveIncomeBuildingsConfig PassiveIncomeBuildings => null;

	public IConfigMarket Market => null;

	public IConfigNotifications ConfigNotifications => null;

	public IFragmentSummonConfig FragmentSummon => null;

	public IConfigFusion Fuse => null;

	public IConfigLoreViewRewards LoreViewRewards => null;

	public IConfigLiveOps LiveOpsConfig => null;

	public IConfigAdRewards AdRewards => null;

	public IConfigAdInterstitial AdInterstitial => null;

	public IConfigCampaign Campaign => null;

	public IConfigData Data => null;

	public IConfigDungeons Dungeons => null;

	public IConfigMissions Missions => null;

	public IConfigFoil ConfigFoil => null;

	public IConfigGuilds ConfigGuilds => null;

	public IConfigGuildDonationLimits ConfigGuildDonationLimits => null;

	public IConfigGuildShop ConfigGuildShop => null;

	public IConfigGuildLevel ConfigGuildLevel => null;

	public IConfigTextInputValidator ConfigTextInputValidator => null;

	public IConfigWheelOfFortune WheelOfFortune => null;

	public IConfigRemoteAssets RemoteAssets => null;

	public IConfigSubscribe SubscribeData => null;

	public IConfigLuckyBoard LuckyBoard => null;

	public IConfigAvatars Avatars => null;

	public IConfigCompensations Compensations => null;

	public IConfigGods Gods => null;

	public IConfigTraits Traits => null;

	public IConfigSoftCurrency SoftCurrency => null;

	public ICodeContainerJint CodeContainerJint => null;

	public IConfigDecks ConfigDecks => null;

	public int Order => 0;

	public IConfigGuildWar DefaultConfigGuildWar => null;

	public IConfigCardSkins CardSkins => null;

	public bool IsInitialize { get; private set; }

	public IModuleConfigCards Cards { get; private set; }

	public IModuleConfigCreator Creator { get; }

	public bool IsLoad => false;

	public event Action OnInitialized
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

	public IConfigGuildWar GetConfigGuildWar(string shard)
	{
		return null;
	}

	public void Initialize(IConfigGlobal globalConfig, Func<bool> isLoad)
	{
	}

	[AsyncStateMachine(typeof(_003CInitialize_003Ed__147))]
	public UniTask Initialize(IDictionary<string, Entity> entityData)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CParseGlobalConfig_003Ed__148))]
	private UniTask<GlobalConfig> ParseGlobalConfig(IDictionary<string, Entity> entityData)
	{
		return default;
	}

	private void Awake()
	{
	}

	private void InitRewardOrders()
	{
	}

	public int CalculateRewardOrder(IDataModelItem item)
	{
		return 0;
	}
}
