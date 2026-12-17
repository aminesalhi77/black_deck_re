namespace BlackDeck;

[NullableContext(1)]
public interface IFeatureBattle : IFeature
{

	public event Action OnBattleSpeedChanged
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public IReadOnlyList<IRectTransformArray> AlliesCardsPosition
	{
		 get { } //Length: 0
	}

	public RectTransform AllyAltarRect
	{
		 get { } //Length: 0
	}

	public bool AnimationsEnable
	{
		 get { } //Length: 0
	}

	public bool BattleIsStarted
	{
		 get { } //Length: 0
	}

	public IBattleLogics BattleLogics
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public IBattleWindow BattleWindow
	{
		 get { } //Length: 0
	}

	public IFeatureBattleCard Card
	{
		 get { } //Length: 0
	}

	public float CurrentBattleSpeed
	{
		 get { } //Length: 0
	}

	public float CurrentDisplayableBattleSpeed
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IRectTransformArray> EnemiesCardsPosition
	{
		 get { } //Length: 0
	}

	public RectTransform EnemyAltarRect
	{
		 get { } //Length: 0
	}

	public RectTransform GuildBossRect
	{
		 get { } //Length: 0
	}

	public bool IsRedealLastBattle
	{
		 get { } //Length: 0
	}

	public bool NeedSetupTowerBar
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public int TowerFinishFloor
	{
		 get { } //Length: 0
	}

	public float TowerProgress
	{
		 get { } //Length: 0
	}

	public int TowerStartFloor
	{
		 get { } //Length: 0
	}

	public bool UIConnected
	{
		 get { } //Length: 0
	}

	public MonoBehaviour WindowObject
	{
		 get { } //Length: 0
	}

	[CompilerGenerated]
	public void add_OnBattleSpeedChanged(Action value) { }

	public void AddCardAltar(IBattleCard battleCard, bool isAlly) { }

	public void AddCardGuildBoss(IBattleCard battleCard) { }

	public void AddCards(IReadOnlyList<IDeckCard> cards, BattleTeamType team, bool shuffle = true) { }

	public void BaseAttack(IBattleCard attackCard, IBattleCard targetCard, Action onCompleteHit, Action onCompleteFull) { }

	public UniTask BattleDefeat() { }

	public UniTask BattleVictory() { }

	public RectTransform DeckPosition(BattleTeamType teamType) { }

	public void DisableBackgroundFade() { }

	public void EffectArrow(Vector3 start, Vector3 finish, ParticleArrowType type, Action onCompleteHit, bool overhead = false) { }

	public void EffectArrow(RectTransform start, RectTransform finish, ParticleArrowType type, Action onCompleteHit, bool overhead = false) { }

	public IReadOnlyList<IRectTransformArray> get_AlliesCardsPosition() { }

	public RectTransform get_AllyAltarRect() { }

	public bool get_AnimationsEnable() { }

	public bool get_BattleIsStarted() { }

	public IBattleLogics get_BattleLogics() { }

	public IBattleWindow get_BattleWindow() { }

	public IFeatureBattleCard get_Card() { }

	public float get_CurrentBattleSpeed() { }

	public float get_CurrentDisplayableBattleSpeed() { }

	public IReadOnlyList<IRectTransformArray> get_EnemiesCardsPosition() { }

	public RectTransform get_EnemyAltarRect() { }

	public RectTransform get_GuildBossRect() { }

	public bool get_IsRedealLastBattle() { }

	public bool get_NeedSetupTowerBar() { }

	public int get_TowerFinishFloor() { }

	public float get_TowerProgress() { }

	public int get_TowerStartFloor() { }

	public bool get_UIConnected() { }

	public MonoBehaviour get_WindowObject() { }

	public ITowerBattleCheckpointUI GetTowerBattleCheckpointUI() { }

	public void GiveCard(IBattleCard card, Action onStart = null, Action onFinish = null) { }

	public void GiveCardGuildBoss(IBattleCard battleCard, Action onStart = null, Action onFinish = null) { }

	public void GiveStealthCard(IBattleCard card) { }

	public void GuildBossEndAnimation() { }

	public void GuildBossStartAnimation() { }

	public void HideAutoplay(bool animation) { }

	public void HideCardsPosition(BattleTeamType team, Action action) { }

	public void HideDamageBubble(IBattleCard card) { }

	public void OnAllyTurnStart() { }

	public void OnAutoplayButtonClick(Action whenBlocked) { }

	public ValueTuple<GameMode, Action> OnLeaveButtonClick() { }

	public void OnXSpeedButtonClick() { }

	[NullableContext(2)]
	public void PlayFX(IBattleCard card, CardAnimationEffectsType type, Action callback = null, Action animationCallback = null) { }

	public void PlayFX(IBattleCard card, CardParticleEffectsType type, Action callback = null) { }

	public void PlayFX(IBattleCard card, CardCanvasEffectsType type) { }

	public void RangedAttack(IBattleCard attackCard, IBattleCard targetCard, ParticleArrowType type, Action onCompleteHit, Action onCompleteFull) { }

	[CompilerGenerated]
	public void remove_OnBattleSpeedChanged(Action value) { }

	public void ResetBattle() { }

	public void ScaleShakeAnimation(IBattleCard card) { }

	public void set_BattleLogics(IBattleLogics value) { }

	public void set_NeedSetupTowerBar(bool value) { }

	public void SetBarText(string text, bool localize = false) { }

	public void SetBattleSpeed(int battleSpeed) { }

	public void SetCardActive() { }

	public void SetCardInactive() { }

	public void SetDefaultGameSpeed() { }

	public void SetGuildBoss(IConfigGuildBoss guildBoss, IConfigGuildBossDifficulty guildBossDifficulty) { }

	public void SetGuildBossBackFxState(bool isActive) { }

	public void SetGuildBossPauseBattle(bool isPause) { }

	public void SetStateLeaveButtonCanvas(bool state) { }

	public void SetupAutoplayBlock() { }

	public void SetupAutoplayDefault() { }

	public void SetupBotConfig(IDataAI enemyBotAI) { }

	public void SetupGodsHp() { }

	public void SetupPlayerConfig(IDataAI playerBotAI) { }

	public void SetupTowerBar(int towerFloor, int unitsCount) { }

	public void ShakeUI(bool full = true) { }

	public void ShakeUIGuildBossAttack() { }

	public void ShowAutoplay(bool animation) { }

	public void ShowCardsPosition(BattleTeamType team, Action action) { }

	public void ShowDamageBubble(IBattleCard card, BigNumber damage, BattleCardUIDamageEffectType type) { }

	public void ShowEnemyArenaUser(IDataModelArenaPlayer arenaPlayer) { }

	public void StartBattle(IDataAI botAI, IDataAI playerAI, bool withUI = false, bool animationsEnable = false, bool randomTeamFirst = false, bool isRedeal = false) { }

	public void StopBattle(Action onClose = null, bool isHideLoadPanel = true, bool force = false) { }

	public void StopFX(IBattleCard card, CardCanvasEffectsType type) { }

	public void TowerCardDestroyed() { }

	public void TowerShowCheckpoint(IReadOnlyList<IDeckCard> cards) { }

	public void UpdateDebug() { }

	public void UpdateDeckCardCount(int count, BattleTeamType teamType) { }

	public void UpdateGodsAbility(BattleTeamType teamType) { }

	public void UpdateGodsHp() { }

	public void UpdateGuildBossAbilityStep() { }

	public void UpdateGuildBossHp() { }

	public void UpdateTextBarByTurn(BattleTeamType currentTeamTurnFirst, BattleTeamType currentTeamTurnSecond) { }

}

