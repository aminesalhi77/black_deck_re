using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using BlackDeck.Data;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnityEngine;

namespace BlackDeck.Features;

public class FeaturePreBattleWindows : FeatureBase, IFeaturePreBattleWindows, IFeature
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CAddEnemyCards_003Ed__104 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<IDataAI> _003C_003Et__builder;

		public FeaturePreBattleWindows _003C_003E4__this;

		public IFeatureTutorialStage tutorialStage;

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
	private struct _003CStartBattle_003Ed__97 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeaturePreBattleWindows _003C_003E4__this;

		public CancellationToken token;

		public bool isUI;

		public bool isRedeal;

		private UniTask<IDataAI>.Awaiter _003C_003Eu__1;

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
	private struct _003CStartBattleGods_003Ed__99 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeaturePreBattleWindows _003C_003E4__this;

		public CancellationToken token;

		private UniTask<IDataAI>.Awaiter _003C_003Eu__1;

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
	private struct _003CStartBattleGuildBoss_003Ed__98 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeaturePreBattleWindows _003C_003E4__this;

		public IConfigGuildBoss guildBoss;

		public IConfigGuildBossDifficulty guildBossDifficulty;

		public CancellationToken token;

		private DataRequestGuildBossStartBattle _003Crequest_003E5__2;

		private UniTask<DataRequestGuildBossStartBattle>.Awaiter _003C_003Eu__1;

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
	private struct _003CTryStartCampaignBattle_003Ed__50 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeaturePreBattleWindows _003C_003E4__this;

		public int currentEpisode;

		public int currentLevel;

		public int campaignDifficulty;

		public CancellationToken token;

		private UniTask<CampaignStartBattleRequest>.Awaiter _003C_003Eu__1;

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
	private struct _003CTryStartDungeonBattle_003Ed__85 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public string id;

		public int level;

		public CancellationToken token;

		private UniTask<DungeonsStartBattleRequest>.Awaiter _003C_003Eu__1;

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

	private IFeatureApplication _featureApplication;

	private IFeatureBattle _featureBattle;

	private IFeatureCampaign _featureCampaign;

	private IFeatureDungeons _featureDungeons;

	private IFeatureTower _featureTower;

	private IFeatureArena _featureArena;

	private IFeatureCardCollection _featureCardCollection;

	private IFeatureDecks _featureDecks;

	private IFeatureGodsDecks _featureGodsDecks;

	private IFeaturePossibleLoot _featurePossibleLoot;

	private IFeatureRewards _featureRewards;

	private IFeatureGuildWar _featureGuildWar;

	private IFeatureTutorial _featureTutorial;

	private IFeatureTimer _featureTimer;

	private IFeatureAdInterstitial _featureAdInterstitial;

	private DataFeatureRank _dataFeatureRank;

	private DataFeatureCardsStats _dataFeatureCardsStats;

	[CompilerGenerated]
	private Action<int> m_OnChangeCampaignDifficulty;

	private int _lastCampaignEpisodeEntered;

	private int _lastCampaignLevelEntered;

	private int _lastDungeonsEpisodeEntered;

	private int _lastDungeonsLevelEntered;

	public IConfigCampaign ConfigCampaign => null;

	public int GetCurrentEpisode => 0;

	public int GetCurrentLevel => 0;

	public int LastOpenEpisodeCampaign => 0;

	public int LastEpisodeCampaignEntered
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public int LastLevelCampaignEntered
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public IConfigDungeons ConfigDungeons => null;

	public int LastEpisodeDungeonsEntered
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public int LastLevelDungeonsEntered
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public int GetSkipTicketCount => 0;

	public Color GetSkipTicketTextColor => default;

	public event Action<int> OnChangeCampaignDifficulty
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

	public bool IsCampaignChapterComplete(int index, ConfigEnums.Difficult difficult)
	{
		return false;
	}

	public bool IsCampaignChapterAvailable(int index, ConfigEnums.Difficult difficult)
	{
		return false;
	}

	public bool IsCampaignChapterActive(int index, ConfigEnums.Difficult difficult)
	{
		return false;
	}

	public int GetCampaignChapterStars(int index, ConfigEnums.Difficult difficult)
	{
		return 0;
	}

	public IConfigCampaignStage GetCampaignStageData(int currentEpisode = -1, int currentLevel = -1)
	{
		return null;
	}

	public bool IsLevelSkipAvailable(int currentEpisode = -1, int currentLevel = -1, int campaignDifficulty = -1)
	{
		return false;
	}

	public int GetCampaignLevelWins(int currentEpisode = -1, int currentLevel = -1, int campaignDifficulty = -1)
	{
		return 0;
	}

	public int GetCampaignLevelStarts(int currentEpisode = -1, int currentLevel = -1, int campaignDifficulty = -1)
	{
		return 0;
	}

	public bool IsCampaignLevelAvailable(int index, ConfigEnums.Difficult difficult)
	{
		return false;
	}

	public int GetCampaignLevelStars(int index, ConfigEnums.Difficult difficult)
	{
		return 0;
	}

	public int GetCampaignLevelStaminaCost(int currentEpisode = -1, int currentLevel = -1, int campaignDifficulty = -1)
	{
		return 0;
	}

	public int GetCampaignLevelStatus(int index)
	{
		return 0;
	}

	public List<IDeckCard> GetCampaignEnemies(out double enemyDeckPower, int currentEpisode = -1, int currentLevel = -1, int campaignDifficulty = -1)
	{
		enemyDeckPower = default;
		return null;
	}

	[AsyncStateMachine(typeof(_003CTryStartCampaignBattle_003Ed__50))]
	public UniTask TryStartCampaignBattle(int currentEpisode, int currentLevel, int campaignDifficulty, CancellationToken token)
	{
		return default;
	}

	public int GetLastLevelInChapterGlobal(int index)
	{
		return 0;
	}

	public int GetLastLevelInChapter(int index)
	{
		return 0;
	}

	public bool CampaignNewEpisodeUnlocked()
	{
		return false;
	}

	public IReadOnlyList<IDataModelItem> GetCampaingPossibleUnlimitedLoot(ref bool excludeEquipments)
	{
		return null;
	}

	public IReadOnlyList<IDataModelItem> GetCampaingPossibleLimitedLoot()
	{
		return null;
	}

	private bool SortLoot(ref List<IDataModelItem> loot)
	{
		return false;
	}

	public (IConfigDungeonChapter, int) GetDungeonChapterById(string id)
	{
		return default;
	}

	public List<IDeckCard> GetDungeonEnemies(string dungeonId, int level)
	{
		return null;
	}

	public List<IDeckCard> GetDungeonEnemies(string dungeonId, int level, out double enemyDeckPower, out double clientPowerShift)
	{
		enemyDeckPower = default;
		clientPowerShift = default;
		return null;
	}

	public int GetDungeonLevelWins(string dungeonId, int level)
	{
		return 0;
	}

	public int GetDungeonLevelStarts(string dungeonId, int level)
	{
		return 0;
	}

	public int GetDungeonLevelStatus(string dungeonId, int level)
	{
		return 0;
	}

	public bool IsDungeonLevelSkipAvailable(string dungeonId, int level)
	{
		return false;
	}

	public bool IsDungeonLevelAvailable(string dungeonId, int level)
	{
		return false;
	}

	public int GetDungeonLevelStaminaCost(string dungeonId, int level)
	{
		return 0;
	}

	public int GetPriceBuyOpenDungeon(string dungeonId)
	{
		return 0;
	}

	public int GetHourPeriodOpenBuy(string dungeonId)
	{
		return 0;
	}

	public void BuyOpenDungeon(string dungeonId)
	{
	}

	private IDungeonConfig GetDungeonConfig(string id)
	{
		return null;
	}

	public IConfigCampaignStage GetTargetDungeonStageData()
	{
		return null;
	}

	public bool IsDungeonEnable(string id)
	{
		return false;
	}

	public DateTime GetDungeonStartTime(string id)
	{
		return default;
	}

	public DateTime GetDungeonEndTime(string id)
	{
		return default;
	}

	public string GetDungeonTimer(string id)
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CTryStartDungeonBattle_003Ed__85))]
	public UniTask TryStartDungeonBattle(string id, int level, CancellationToken token)
	{
		return default;
	}

	public IReadOnlyList<IDataModelItem> GetDungeonAllLoot()
	{
		return null;
	}

	public bool GetFreeUnitsSlots()
	{
		return false;
	}

	public bool GetFreeHeroSlots()
	{
		return false;
	}

	public bool IsEnoughStamina(int cost)
	{
		return false;
	}

	public bool SetUserCardsByMode(ConfigEnums.GameMode modeType)
	{
		return false;
	}

	private void NormalizeParams(ref int currentEpisode, ref int currentLevel)
	{
	}

	private void NormalizeParams(ref int currentEpisode, ref int currentLevel, ref int campaignDifficulty)
	{
	}

	[AsyncStateMachine(typeof(_003CStartBattle_003Ed__97))]
	public UniTask StartBattle(CancellationToken token, bool isRedeal = false, bool isUI = true)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CStartBattleGuildBoss_003Ed__98))]
	public UniTask StartBattleGuildBoss(IConfigGuildBoss guildBoss, IConfigGuildBossDifficulty guildBossDifficulty, CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CStartBattleGods_003Ed__99))]
	public UniTask StartBattleGods(CancellationToken token)
	{
		return default;
	}

	public void StartTestBattleGods()
	{
	}

	public void StartTestFightBattleGods()
	{
	}

	public void StartTestBattle(IReadOnlyList<IDeckCard> allyCards, IReadOnlyList<IDeckCard> enemiesCards, ConfigEnums.GameMode mode)
	{
	}

	private (List<IDeckCard>, IFeatureTutorialStage) AddAllyCards()
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CAddEnemyCards_003Ed__104))]
	private UniTask<IDataAI> AddEnemyCards(IFeatureTutorialStage tutorialStage, CancellationToken token)
	{
		return default;
	}

	private void SendAnalytics()
	{
	}

	public string GetLootId(IDataModelItem item)
	{
		return null;
	}
}
