namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class BattleWindowLogic : IBattleWindowLogic
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass27_0
	{
		[Nullable(0)]
		public Action action; //Field offset: 0x10

		public <>c__DisplayClass27_0() { }

		internal void <ShowCardsPosition>b__0() { }

		internal void <ShowCardsPosition>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass28_0
	{
		[Nullable(0)]
		public Action action; //Field offset: 0x10

		public <>c__DisplayClass28_0() { }

		internal void <HideCardsPosition>b__0() { }

		internal void <HideCardsPosition>b__1() { }

	}

	private static Tween _tweenAutoplay; //Field offset: 0x0
	private static Tween _tweenAutoplayLight; //Field offset: 0x8
	private static Tween _tweenX2; //Field offset: 0x10
	private static Tween _tweenX2Light; //Field offset: 0x18
	[CompilerGenerated]
	private BattleWindowFields <Fields>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private BattleWindowAnimation <Animation>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private BattleWindowFX <FX>k__BackingField; //Field offset: 0x20
	private Tween _deckTweenAlly; //Field offset: 0x28
	private Tween _deckTweenEnemy; //Field offset: 0x30
	private Tween _deckBackgroundFadeAlly; //Field offset: 0x38
	private Tween _deckBackgroundFadeEnemy; //Field offset: 0x40
	private Tween _cardsPositionFadeAlly; //Field offset: 0x48
	private Tween _cardsPositionFadeEnemy; //Field offset: 0x50
	private Tween _enemyPanelTween; //Field offset: 0x58

	public private BattleWindowAnimation Animation
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public private BattleWindowFields Fields
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public private BattleWindowFX FX
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public BattleWindowLogic() { }

	[CompilerGenerated]
	private void <UpdateDeckCardCount>g__Action1|16_0() { }

	[CompilerGenerated]
	private void <UpdateDeckCardCount>g__Action1|16_2() { }

	[CompilerGenerated]
	private void <UpdateDeckCardCount>g__Action2|16_1() { }

	[CompilerGenerated]
	private void <UpdateDeckCardCount>g__Action2|16_3() { }

	public override void DisableBackgroundFade() { }

	[CompilerGenerated]
	private BattleWindowAnimation get_Animation() { }

	[CompilerGenerated]
	private BattleWindowFields get_Fields() { }

	[CompilerGenerated]
	private BattleWindowFX get_FX() { }

	public override void GiveCard(IBattleCardUI cardUI, bool isLeader, Vector2 scaleDefault, BattleTeamType cardTeamType, Action onStart = null, Action onFinish = null) { }

	public override void GiveCardGods(IBattleCardUI cardUI, bool isLeader, Vector2 scaleDefault, BattleTeamType cardTeamType, Action onStart = null, Action onFinish = null) { }

	public override void GiveCardGuildBoss(Vector3 startPosition, IBattleCardUI cardUI, Action onStart, Action onFinish) { }

	public override void GiveStealthCard(IBattleCardUI cardUI, bool isLeader, Vector2 scaleDefault) { }

	private void Hide(ref Tween tween, Image image, Transform rectTransform, ref Tween tweenLight, CanvasGroup light, bool animation) { }

	public override void HideAutoplay(bool animation) { }

	public override void HideCardsPosition(BattleTeamType team, Action action) { }

	public override void HideXSpeed(bool animation) { }

	public void ResetElement() { }

	[CompilerGenerated]
	public void set_Animation(BattleWindowAnimation value) { }

	[CompilerGenerated]
	public void set_Fields(BattleWindowFields value) { }

	[CompilerGenerated]
	public void set_FX(BattleWindowFX value) { }

	public override void SetBackground(string spriteName) { }

	public void SetBackgroundFade(BattleTeamType team) { }

	public void SetCardOrderDefault(IBattleCardUI cardUI, BattleTeamType teamType) { }

	public void SetCardOrderOverhead(IBattleCardUI cardUI) { }

	public override void SetupAutoplayBlock() { }

	public override void SetupAutoplayDefault() { }

	private void Show(ref Tween tween, Image image, Transform rectTransform, ref Tween tweenLight, CanvasGroup light, bool animation) { }

	public override void ShowAutoplay(bool animation) { }

	public override void ShowCardsPosition(BattleTeamType team, Action action) { }

	public override void ShowEnemyArenaUser(IDataModelArenaPlayer arenaPlayer) { }

	public override void ShowXSpeed(bool animation) { }

	private void StopLight(ref Tween tween, ref Tween tweenLight) { }

	private void StopTween(Tween tween) { }

	public override void UpdateDeckCardCount(int count, BattleTeamType team) { }

	public override void UpdateTextBarByTurn(BattleTeamType currentTeamTurnFirst, BattleTeamType currentTeamTurnSecond) { }

}

