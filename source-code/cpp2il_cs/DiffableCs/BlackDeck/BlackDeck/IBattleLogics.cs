namespace BlackDeck;

[NullableContext(1)]
public interface IBattleLogics
{

	public event Action OnTurnStarted
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public IBattleLogicsAI AI
	{
		 get { } //Length: 0
	}

	public int AllTurnNumber
	{
		 get { } //Length: 0
	}

	public int AllyTurnNumber
	{
		 get { } //Length: 0
	}

	public IBattleLogicsAutoplay Autoplay
	{
		 get { } //Length: 0
	}

	public int BattleCardID
	{
		 get { } //Length: 0
	}

	public IBattleLogs BattleLogs
	{
		 get { } //Length: 0
	}

	public bool BlockGiveCardsAlly
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public bool BlockGiveCardsEnemy
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public CancellationTokenSource CancellationToken
	{
		 get { } //Length: 0
	}

	public BattleTeamType CurrentTeamTurnFirst
	{
		 get { } //Length: 0
	}

	public BattleTeamType CurrentTeamTurnSecond
	{
		 get { } //Length: 0
	}

	public int DeadCardInProgress
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public IBattleLogicsDelivery Delivery
	{
		 get { } //Length: 0
	}

	public IFeatureApplication FeatureApplication
	{
		 get { } //Length: 0
	}

	public IFeatureBattle FeatureBattle
	{
		 get { } //Length: 0
	}

	public IFeatureCampaign FeatureCampaign
	{
		 get { } //Length: 0
	}

	public IFeatureCardCollection FeatureCardCollection
	{
		 get { } //Length: 0
	}

	public IFeatureCardInfo FeatureCardInfo
	{
		 get { } //Length: 0
	}

	public IFeatureTutorial FeatureTutorial
	{
		 get { } //Length: 0
	}

	public IBattleLogicsFields Fields
	{
		 get { } //Length: 0
	}

	public int GameFinished
	{
		 get { } //Length: 0
	}

	public GameMode GameMode
	{
		 get { } //Length: 0
	}

	public bool GameStarted
	{
		 get { } //Length: 0
	}

	public bool IsAttackAnimation
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public bool IsBothTeamControl
	{
		 get { } //Length: 0
	}

	public bool IsLeave
	{
		 get { } //Length: 0
	}

	public bool IsPauseMove
	{
		 set { } //Length: 0
	}

	public bool MoveAvailable
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IBattleCard> StartCardsAlly
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IBattleCard> StartCardsEnemy
	{
		 get { } //Length: 0
	}

	public bool StaticTriggerRepeat
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public bool StopEveryTurn
	{
		 set { } //Length: 0
	}

	public IBattleLogicsTrigger Trigger
	{
		 get { } //Length: 0
	}

	public int TurnNumber
	{
		 get { } //Length: 0
	}

	public int TurnNumberAutoplay
	{
		 get { } //Length: 0
	}

	public IBattleLogicsUtils Utils
	{
		 get { } //Length: 0
	}

	[CompilerGenerated]
	public void add_OnTurnStarted(Action value) { }

	public UniTask AdResurrect(IBattleCard card, RectTransform rectTransform) { }

	[NullableContext(0)]
	public UniTask<Boolean> Delay(int millisecondsDelay, bool ignoreTimeScale = false) { }

	public UniTask ExecuteTriggerTurnGodsAlly(IBattleCard targetCard) { }

	public IBattleLogicsAI get_AI() { }

	public int get_AllTurnNumber() { }

	public int get_AllyTurnNumber() { }

	public IBattleLogicsAutoplay get_Autoplay() { }

	public int get_BattleCardID() { }

	public IBattleLogs get_BattleLogs() { }

	public bool get_BlockGiveCardsAlly() { }

	public bool get_BlockGiveCardsEnemy() { }

	public CancellationTokenSource get_CancellationToken() { }

	public BattleTeamType get_CurrentTeamTurnFirst() { }

	public BattleTeamType get_CurrentTeamTurnSecond() { }

	public int get_DeadCardInProgress() { }

	public IBattleLogicsDelivery get_Delivery() { }

	public IFeatureApplication get_FeatureApplication() { }

	public IFeatureBattle get_FeatureBattle() { }

	public IFeatureCampaign get_FeatureCampaign() { }

	public IFeatureCardCollection get_FeatureCardCollection() { }

	public IFeatureCardInfo get_FeatureCardInfo() { }

	public IFeatureTutorial get_FeatureTutorial() { }

	public IBattleLogicsFields get_Fields() { }

	public int get_GameFinished() { }

	public GameMode get_GameMode() { }

	public bool get_GameStarted() { }

	public bool get_IsAttackAnimation() { }

	public bool get_IsBothTeamControl() { }

	public bool get_IsLeave() { }

	public bool get_MoveAvailable() { }

	public IReadOnlyList<IBattleCard> get_StartCardsAlly() { }

	public IReadOnlyList<IBattleCard> get_StartCardsEnemy() { }

	public bool get_StaticTriggerRepeat() { }

	public IBattleLogicsTrigger get_Trigger() { }

	public int get_TurnNumber() { }

	public int get_TurnNumberAutoplay() { }

	public IBattleLogicsUtils get_Utils() { }

	public bool InProgressBaseAttack() { }

	public bool InProgressGivesCards() { }

	public bool IsGodsRestart() { }

	[NullableContext(2)]
	public bool IsValidRogueDaggerTarget(IBattleCard card) { }

	public UniTaskVoid LeaveGame() { }

	[CompilerGenerated]
	public void remove_OnTurnStarted(Action value) { }

	public void Reset(bool isDispose = false) { }

	public void set_BlockGiveCardsAlly(bool value) { }

	public void set_BlockGiveCardsEnemy(bool value) { }

	public void set_DeadCardInProgress(int value) { }

	public void set_IsAttackAnimation(bool value) { }

	public void set_IsPauseMove(bool value) { }

	public void set_StaticTriggerRepeat(bool value) { }

	public void set_StopEveryTurn(bool value) { }

	public void StartBattle(bool randomTeamFirst = false) { }

	public UniTaskVoid StartMove(IBattleCard attackCard, IBattleCard targetCard) { }

	public UniTaskVoid TryContinueFight() { }

	[NullableContext(0)]
	public UniTask<Boolean> Wait(bool delay = true) { }

	[NullableContext(0)]
	public UniTask<Boolean> WaitDeliveryEffectInProgress() { }

	[NullableContext(0)]
	public UniTask<Boolean> WaitForEndOfFrame() { }

	[NullableContext(0)]
	public UniTask<Boolean> WaitWhile(Func<Boolean> predicate) { }

}

