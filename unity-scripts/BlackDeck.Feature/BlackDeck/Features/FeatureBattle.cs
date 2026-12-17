using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using BlackDeck.Data;
using BlackDeck.Network;
using BlackDeck.UI;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnityEngine;

namespace BlackDeck.Features;

public class FeatureBattle : FeatureBase, IFeatureBattle, IFeature
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass56_0
	{
		public TowerCheckPointWindow window;

		internal bool _003CBattleVictoryTower_003Eb__0()
		{
			return false;
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CBattleDefeat_003Ed__45 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureBattle _003C_003E4__this;

		private CancellationToken _003Ctoken_003E5__2;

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
	private struct _003CBattleDefeatTower_003Ed__57 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureBattle _003C_003E4__this;

		public CancellationToken token;

		private TowerFinishBattleRequest _003Crequest_003E5__2;

		private UniTask<TowerFinishBattleRequest>.Awaiter _003C_003Eu__1;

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
	private struct _003CBattleVictory_003Ed__44 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureBattle _003C_003E4__this;

		private CancellationToken _003Ctoken_003E5__2;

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
	private struct _003CBattleVictoryTower_003Ed__56 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureBattle _003C_003E4__this;

		public CancellationToken token;

		private _003C_003Ec__DisplayClass56_0 _003C_003E8__1;

		private List<IDataModelItem> _003Crewards_003E5__2;

		private UniTask<TowerCheckpointClearedRequest>.Awaiter _003C_003Eu__1;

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
	private struct _003CCampaignBattleDefeat_003Ed__53 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureBattle _003C_003E4__this;

		public CancellationToken token;

		private bool _003CautoGrinding_003E5__2;

		private CampaignFinishBattleRequest _003Crequest_003E5__3;

		private UniTask<CampaignFinishBattleRequest>.Awaiter _003C_003Eu__1;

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
	private struct _003CCampaignBattleVictory_003Ed__52 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureBattle _003C_003E4__this;

		public CancellationToken token;

		private IConfigCampaignStage _003CdungeonData_003E5__2;

		private int _003CaliveCards_003E5__3;

		private int _003Cstars_003E5__4;

		private bool _003CautoGrinding_003E5__5;

		private CampaignFinishBattleRequest _003Crequest_003E5__6;

		private IReadOnlyList<IDataModelItem> _003Cloot_003E5__7;

		private UniTask<CampaignFinishBattleRequest>.Awaiter _003C_003Eu__1;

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
	private struct _003CDungeonBattleDefeat_003Ed__55 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureBattle _003C_003E4__this;

		public CancellationToken token;

		private IConfigDungeonChapter _003Cchapter_003E5__2;

		private bool _003CautoGrinding_003E5__3;

		private DungeonsFinishBattleRequest _003Crequest_003E5__4;

		private UniTask<DungeonsFinishBattleRequest>.Awaiter _003C_003Eu__1;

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
	private struct _003CDungeonBattleVictory_003Ed__54 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureBattle _003C_003E4__this;

		public CancellationToken token;

		private IConfigDungeonChapter _003Cchapter_003E5__2;

		private bool _003CautoGrinding_003E5__3;

		private DungeonsFinishBattleRequest _003Crequest_003E5__4;

		private UniTask<DungeonsFinishBattleRequest>.Awaiter _003C_003Eu__1;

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
	private struct _003CGuildBossBattleVictory_003Ed__58 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CancellationToken token;

		public FeatureBattle _003C_003E4__this;

		private DataRequestGuildBossSpendEnergy _003CspendEnergyRequest_003E5__2;

		private long _003Cdamage_003E5__3;

		private long _003CuserDamage_003E5__4;

		private DataRequestGuildBossFinishBattle _003CfinishBattleRequest_003E5__5;

		private UniTask<DataRequestGuildBossSpendEnergy>.Awaiter _003C_003Eu__1;

		private UniTask<long>.Awaiter _003C_003Eu__2;

		private UniTask<DataRequestGuildBossFinishBattle>.Awaiter _003C_003Eu__3;

		private UniTask.Awaiter _003C_003Eu__4;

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
	private struct _003CGuildWarBattleFinish_003Ed__59 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureBattle _003C_003E4__this;

		public CancellationToken token;

		public bool isVictory;

		private IReadOnlyDictionary<string, IBattleCard> _003CstartEnemyCards_003E5__2;

		private IReadOnlyList<IBattleCard> _003CremainingEnemyBattleCards_003E5__3;

		private List<IDeckCard> _003CremainingEnemyCards_003E5__4;

		private NetworkGuildWarChampion _003CdefenderChampion_003E5__5;

		private List<string> _003CallEnemyAliveCards_003E5__6;

		private NetworkGuildWarAction _003CwarAction_003E5__7;

		private NetworkGuildWarAction _003CresultAction_003E5__8;

		private List<IDeckCard> _003CenemyCards_003E5__9;

		private Dictionary<string, ICardLevelProgress> _003CcardsProgress_003E5__10;

		private UniTask<NetworkRequestBase2<NetworkResultGuildWarBattleResult>>.Awaiter _003C_003Eu__1;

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
	private struct _003CGuildWarGodsBattleFinish_003Ed__60 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureBattle _003C_003E4__this;

		public CancellationToken token;

		public bool isVictory;

		private List<IDeckCard> _003CenemyCardsList_003E5__2;

		private NetworkGuildWarChampion _003CdefenderChampion_003E5__3;

		private NetworkGuildWarAction _003CwarAction_003E5__4;

		private NetworkRequestBase2<NetworkResultGuildWarGodBattleResult> _003CbattleCompleteResult_003E5__5;

		private NetworkGuildWarAction _003CresultAction_003E5__6;

		private IReadOnlyList<IDeckCard> _003CenemyCards_003E5__7;

		private UniTask<NetworkRequestBase2<NetworkResultGuildWarGodBattleResult>>.Awaiter _003C_003Eu__1;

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

	private const float DEFAULT_GAME_SPEED = 1f;

	[CompilerGenerated]
	private Action m_OnBattleSpeedChanged;

	private FeatureBattleCard _card;

	public IFeatureApplication FeatureApplication;

	public IFeatureCampaign FeatureCampaign;

	public IFeatureTutorial FeatureTutorial;

	private IFeaturePreBattleWindows _featurePreBattleWindows;

	private IFeatureAutoGrinding _featureAutoGrinding;

	private IFeatureArena _featureArena;

	private IFeatureTower _featureTower;

	private IFeatureAdInterstitial _featureAdInterstitial;

	private IFeatureGuildBoss _featureGuildBoss;

	private IFeatureGuildWar _featureGuildWar;

	private IFeatureCardCollection _featureCardCollection;

	private IFeatureDecks _featureDecks;

	private IFeatureRewards _featureRewards;

	public DataFeatureRank DataFeatureRank;

	private DataFeatureCardsStats _dataFeatureCardsStats;

	private bool _waitAdInterstitial;

	private bool _battleIsStarted;

	private bool _saveStateAnimations;

	private const string CARD_PARTICLE_SQUARE_SUFFIX = "_Square";

	private int _totalUnits;

	private int _killUnitsCount;

	private AltarBattleCard _enemyAltar;

	private AltarBattleCard _allyAltar;

	private bool _isGuildBossPause;

	private float _guildBossTimeScale;

	private GuildBossCard _guildBossCard;

	public bool BattleIsStarted => false;

	public IFeatureBattleCard Card => null;

	public IBattleLogics BattleLogics { get; set; }

	public bool IsRedealLastBattle { get; private set; }

	public float CurrentBattleSpeed => 0f;

	public float CurrentDisplayableBattleSpeed => 0f;

	public bool IsShowPowersInfoDebug
	{
		set
		{
		}
	}

	public bool IsShowMoveInfoDebug
	{
		set
		{
		}
	}

	public bool IsShowBalanceInfoDebug
	{
		set
		{
		}
	}

	public bool IsTurnBasedDebug
	{
		set
		{
		}
	}

	public IBattleWindow BattleWindow { get; private set; }

	public MonoBehaviour WindowObject { get; private set; }

	public bool UIConnected => false;

	public bool AnimationsEnable { get; private set; }

	public float CardScaleDefault => 0f;

	public IReadOnlyList<IRectTransformArray> AlliesCardsPosition => null;

	public IReadOnlyList<IRectTransformArray> EnemiesCardsPosition => null;

	public int TowerStartFloor { get; private set; }

	public int TowerFinishFloor { get; private set; }

	public bool NeedSetupTowerBar { get; set; }

	public float TowerProgress => 0f;

	public RectTransform EnemyAltarRect => null;

	public RectTransform AllyAltarRect => null;

	public RectTransform GuildBossRect => null;

	public event Action OnBattleSpeedChanged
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

	public void StartBattle(IDataAI botAI, IDataAI playerAI, bool withUI = false, bool animationsEnable = false, bool randomTeamFirst = false, bool isRedeal = false)
	{
	}

	public void StopBattle(Action onClose = null, bool isHideLoadPanel = true, bool force = false)
	{
	}

	public void SetDefaultGameSpeed()
	{
	}

	public void ResetBattle()
	{
	}

	[AsyncStateMachine(typeof(_003CBattleVictory_003Ed__44))]
	public UniTask BattleVictory()
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CBattleDefeat_003Ed__45))]
	public UniTask BattleDefeat()
	{
		return default;
	}

	public void AddCards(IReadOnlyList<IDeckCard> cards, ConfigEnums.BattleTeamType team, bool shuffle = true)
	{
	}

	public void SetupBotConfig(IDataAI enemyBotAI)
	{
	}

	public void SetupPlayerConfig(IDataAI playerBotAI)
	{
	}

	public (ConfigEnums.GameMode, Action) OnLeaveButtonClick()
	{
		return default;
	}

	public void OnAutoplayButtonClick(Action whenBlocked)
	{
	}

	public void OnXSpeedButtonClick()
	{
	}

	[AsyncStateMachine(typeof(_003CCampaignBattleVictory_003Ed__52))]
	private UniTask CampaignBattleVictory(CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CCampaignBattleDefeat_003Ed__53))]
	private UniTask CampaignBattleDefeat(CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CDungeonBattleVictory_003Ed__54))]
	private UniTask DungeonBattleVictory(CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CDungeonBattleDefeat_003Ed__55))]
	private UniTask DungeonBattleDefeat(CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CBattleVictoryTower_003Ed__56))]
	private UniTask BattleVictoryTower(CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CBattleDefeatTower_003Ed__57))]
	private UniTask BattleDefeatTower(CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CGuildBossBattleVictory_003Ed__58))]
	private UniTask GuildBossBattleVictory(CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CGuildWarBattleFinish_003Ed__59))]
	private UniTask GuildWarBattleFinish(bool isVictory, CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CGuildWarGodsBattleFinish_003Ed__60))]
	private UniTask GuildWarGodsBattleFinish(bool isVictory, CancellationToken token)
	{
		return default;
	}

	private void GodsTestFightBattleFinish(bool isVictory)
	{
	}

	private BigNumber DeckPowerEnemyCards(IReadOnlyList<IBattleCard> cards)
	{
		return default;
	}

	private void OnAfterInterstitial()
	{
	}

	private void OnAutoPlayBattleSpeedChanged()
	{
	}

	public void UpdateDebug()
	{
	}

	private void OpenBattleWindow()
	{
	}

	private string GetBattleWindowTag()
	{
		return null;
	}

	private void CloseBattleWindow(Action onClose, bool isHideLoadPanel = true)
	{
	}

	private void ResetBattleWindow()
	{
	}

	private void UpdateAutoplayButton()
	{
	}

	private void UpdateMainButton()
	{
	}

	private void UpdateBackground()
	{
	}

	private ConfigEnums.CardParticleEffectsType GetCardFXSquareType(ConfigEnums.CardParticleEffectsType inType)
	{
		return ConfigEnums.CardParticleEffectsType.None;
	}

	private ConfigEnums.CardAnimationEffectsType GetCardFXSquareType(ConfigEnums.CardAnimationEffectsType inType)
	{
		return ConfigEnums.CardAnimationEffectsType.None;
	}

	private ConfigEnums.CardCanvasEffectsType GetCardFXSquareType(ConfigEnums.CardCanvasEffectsType inType)
	{
		return ConfigEnums.CardCanvasEffectsType.None;
	}

	public void ShowCardsPosition(ConfigEnums.BattleTeamType team, Action action)
	{
	}

	public void HideCardsPosition(ConfigEnums.BattleTeamType team, Action action)
	{
	}

	public RectTransform DeckPosition(ConfigEnums.BattleTeamType teamType)
	{
		return null;
	}

	public void GiveStealthCard(IBattleCard card)
	{
	}

	public void GiveCard(IBattleCard card, Action onStart = null, Action onFinish = null)
	{
	}

	public void OnAllyTurnStart()
	{
	}

	public void SetStateLeaveButtonCanvas(bool state)
	{
	}

	public void UpdateDeckCardCount(int count, ConfigEnums.BattleTeamType teamType)
	{
	}

	public void SetBarText(string text, bool localize = false)
	{
	}

	public void UpdateTextBarByTurn(ConfigEnums.BattleTeamType currentTeamTurnFirst, ConfigEnums.BattleTeamType currentTeamTurnSecond)
	{
	}

	public void DisableBackgroundFade()
	{
	}

	public void ShowEnemyArenaUser(IDataModelArenaPlayer arenaPlayer)
	{
	}

	public void SetupAutoplayDefault()
	{
	}

	public void SetupAutoplayBlock()
	{
	}

	public void ShowAutoplay(bool animation)
	{
	}

	public void SetBattleSpeed(int battleSpeed)
	{
	}

	public void HideAutoplay(bool animation)
	{
	}

	public void BaseAttack(IBattleCard attackCard, IBattleCard targetCard, Action onCompleteHit, Action onCompleteFull)
	{
	}

	public void RangedAttack(IBattleCard attackCard, IBattleCard targetCard, ConfigEnums.ParticleArrowType type, Action onCompleteHit, Action onCompleteFull)
	{
	}

	public void EffectArrow(RectTransform start, RectTransform finish, ConfigEnums.ParticleArrowType type, Action onCompleteHit, bool overhead = false)
	{
	}

	public void EffectArrow(Vector3 start, Vector3 finish, ConfigEnums.ParticleArrowType type, Action onCompleteHit, bool overhead = false)
	{
	}

	public void ScaleShakeAnimation(IBattleCard card)
	{
	}

	public void ShakeUI(bool full = true)
	{
	}

	public void ShakeUIGuildBossAttack()
	{
	}

	public void ShowDamageBubble(IBattleCard card, BigNumber damage, BattleCardUIDamageEffectType type)
	{
	}

	public void HideDamageBubble(IBattleCard card)
	{
	}

	public void PlayFX(IBattleCard card, ConfigEnums.CardParticleEffectsType type, Action? callback = null)
	{
	}

	public void PlayFX(IBattleCard card, ConfigEnums.CardCanvasEffectsType type)
	{
	}

	public void PlayFX(IBattleCard card, ConfigEnums.CardAnimationEffectsType type, Action? callback = null, Action? animationCallback = null)
	{
	}

	public void StopFX(IBattleCard card, ConfigEnums.CardCanvasEffectsType type)
	{
	}

	public void SetupTowerBar(int towerFloor, int unitsCount)
	{
	}

	public ITowerBattleCheckpointUI GetTowerBattleCheckpointUI()
	{
		return null;
	}

	public void TowerShowCheckpoint(IReadOnlyList<IDeckCard> cards)
	{
	}

	public void TowerCardDestroyed()
	{
	}

	public void UpdateGodsAbility(ConfigEnums.BattleTeamType teamType)
	{
	}

	public void SetupGodsHp()
	{
	}

	public void UpdateGodsHp()
	{
	}

	public void AddCardAltar(IBattleCard battleCard, bool isAlly)
	{
	}

	public void SetGuildBoss(IConfigGuildBoss guildBoss, IConfigGuildBossDifficulty guildBossDifficulty)
	{
	}

	public void GiveCardGuildBoss(IBattleCard battleCard, Action onStart = null, Action onFinish = null)
	{
	}

	public void AddCardGuildBoss(IBattleCard battleCard)
	{
	}

	public void UpdateGuildBossHp()
	{
	}

	public void UpdateGuildBossAbilityStep()
	{
	}

	public void GuildBossStartAnimation()
	{
	}

	public void GuildBossEndAnimation()
	{
	}

	public void SetGuildBossBackFxState(bool isActive)
	{
	}

	public void SetCardInactive()
	{
	}

	public void SetCardActive()
	{
	}

	public void SetGuildBossPauseBattle(bool isPause)
	{
	}
}
