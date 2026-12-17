namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public class FeatureBattleCard : IFeatureBattleCard
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IBattleCardAbilityBase, Boolean> <>9__34_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<IBattleCardAbilityBase, Boolean> <>9__35_0; //Field offset: 0x10
		[Nullable(0)]
		public static Func<IBattleCard, Boolean> <>9__36_0; //Field offset: 0x18
		[Nullable(0)]
		public static Func<IBattleCard, Boolean> <>9__36_1; //Field offset: 0x20
		[Nullable(0)]
		public static Func<IBattleCard, Boolean> <>9__36_2; //Field offset: 0x28
		[Nullable(0)]
		public static Func<IBattleCard, Boolean> <>9__36_3; //Field offset: 0x30
		[Nullable(0)]
		public static Func<IBattleCard, Boolean> <>9__36_4; //Field offset: 0x38
		[Nullable(0)]
		public static Func<IBattleCardEffect, Boolean> <>9__73_0; //Field offset: 0x40

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <ActiveTeamCards>b__36_0(IBattleCard c) { }

		[NullableContext(0)]
		internal bool <ActiveTeamCards>b__36_1(IBattleCard c) { }

		[NullableContext(0)]
		internal bool <ActiveTeamCards>b__36_2(IBattleCard c) { }

		[NullableContext(0)]
		internal bool <ActiveTeamCards>b__36_3(IBattleCard c) { }

		[NullableContext(0)]
		internal bool <ActiveTeamCards>b__36_4(IBattleCard c) { }

		[NullableContext(0)]
		internal bool <CheckAvailableMove>b__34_0(IBattleCardAbilityBase a) { }

		[NullableContext(0)]
		internal bool <GetCheckCondition>b__35_0(IBattleCardAbilityBase a) { }

		[NullableContext(0)]
		internal bool <UpdateAbilitiesIcons>b__73_0(IBattleCardEffect e) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass31_0
	{
		[Nullable(0)]
		public IDeckCard card; //Field offset: 0x10

		public <>c__DisplayClass31_0() { }

		[NullableContext(0)]
		internal bool <GetBattleCard>b__0(IBattleCard v) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass73_0
	{
		[Nullable(0)]
		public string icon; //Field offset: 0x10

		public <>c__DisplayClass73_0() { }

		[NullableContext(0)]
		internal bool <UpdateAbilitiesIcons>b__1(BattleCardUIAbilityIconData a) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass73_1
	{
		[Nullable(0)]
		public string icon; //Field offset: 0x10

		public <>c__DisplayClass73_1() { }

		[NullableContext(0)]
		internal bool <UpdateAbilitiesIcons>b__2(BattleCardUIAbilityIconData a) { }

	}

	private readonly FeatureBattle _battle; //Field offset: 0x10
	private readonly IFeatureCardCollection _featureCardCollection; //Field offset: 0x18
	private readonly Dictionary<IBattleCard, IBattleCardUI> _cardsUI; //Field offset: 0x20
	private readonly Dictionary<IBattleCardUI, IBattleCard> _cards; //Field offset: 0x28
	private readonly HashSet<String> _classAbilityIcons; //Field offset: 0x30
	private IBattleCard _lastTapOnCard; //Field offset: 0x38

	public override Sprite ElementShieldTexture
	{
		 get { } //Length: 292
	}

	public override Sprite FireTexture
	{
		 get { } //Length: 288
	}

	public override Sprite FrostTexture
	{
		 get { } //Length: 292
	}

	public override Sprite GroundTexture
	{
		 get { } //Length: 292
	}

	public override Sprite LightningTexture
	{
		 get { } //Length: 292
	}

	public override Sprite PoisonTexture
	{
		 get { } //Length: 292
	}

	public FeatureBattleCard(FeatureBattle battle, IFeatureCardCollection featureCardCollection) { }

	private void ActiveTeamCards(IBattleCard battleCard, BattleTeamType teamType, bool isAllies = false) { }

	public override void AddCard(IBattleCard card, RectTransform rectTransform, bool isDefault = true) { }

	public override void AddCardUI(IBattleCard card, IBattleCardUI cardUI) { }

	private void CheckAvailableMove(IBattleCard battleCard, IBattleCardUI battleCardUI) { }

	public override void DamageBubble(IBattleCard card, BigNumber damage, BattleCardUIDamageEffectType type) { }

	public override void Deflect(IBattleCard card, BattleCardUIDeflectEffectType type) { }

	public void EnableGodPhaseOutCounter(IBattleCard card, bool isEnable) { }

	public override void EnablePhaseOutCounter(IBattleCard card, bool isEnable) { }

	protected virtual void Finalize() { }

	public override Sprite get_ElementShieldTexture() { }

	public override Sprite get_FireTexture() { }

	public override Sprite get_FrostTexture() { }

	public override Sprite get_GroundTexture() { }

	public override Sprite get_LightningTexture() { }

	public override Sprite get_PoisonTexture() { }

	public override IBattleCard GetBattleCard(IDeckCard card) { }

	public override IBattleCard GetCard(IBattleCardUI cardUI) { }

	public override RectTransform GetCardRect(IBattleCard card) { }

	public override IBattleCardUI GetCardUI(IBattleCard card) { }

	private bool GetCheckCondition(IBattleCard battleCard, BattleTeamType teamType) { }

	public override void Hide(IBattleCard card) { }

	public override bool IsActive(IBattleCard card) { }

	public override bool IsCardShow(IBattleCard card) { }

	private bool IsClassAbilityIcon(BattleCardUIAbilityIconData abilityIconData) { }

	public override bool IsHighlight(IBattleCard card) { }

	public override bool IsInfoShow(IBattleCard card) { }

	public override bool IsShieldShow(IBattleCard card) { }

	public override void OnPressCard(IBattleCardUI cardUI) { }

	public override void OnTapCard(IBattleCardUI cardUI) { }

	public override void RemoveCard(IBattleCard card) { }

	public void Reset() { }

	private void ResetAvailableMove() { }

	public override void SetAdResurrectTimer(IBattleCard card, float delay) { }

	public override void SetAdResurrectVariants(IBattleCard card, String[] cards) { }

	public override void SetCardActive(IBattleCard card) { }

	public override void SetCardInactive(IBattleCard card) { }

	public override void SetCardLight(IBattleCard card, bool isLeader) { }

	public override void SetDeadStatusEffect(IBattleCard card) { }

	public override void SetEffectTurns(IBattleCard card, int value) { }

	public override void SetEffectValue(IBattleCard card, float value) { }

	public override void SetHighlight(IBattleCard card) { }

	public override void SetPatternIcon(IBattleCard card) { }

	public override void SetStateInfo(IBattleCard card, bool state) { }

	public override void SetStateShield(IBattleCard card, bool state) { }

	public override void SetStatusEffect(IBattleCard card, AbilityType type) { }

	public override void SetUnhighlight(IBattleCard card) { }

	public override void SetupAttackTypeIcon(IBattleCard card) { }

	public override void Show(IBattleCard card) { }

	private void ShowCardInfo(IDeckCard deckCard, IBattleCard battleCard) { }

	public override void ShowCardInfo(IBattleCard card) { }

	public override void ShowCardInfo(IDeckCard card) { }

	public override void StartDaggerSwing(IBattleCard card, IBattleCard targetCard) { }

	public override void StatusEffectReset(IBattleCard card) { }

	public override void StopDaggerSwing(IBattleCard card) { }

	public override void UpdateAbilitiesIcons(IBattleCard card) { }

	public override void UpdateCard(IBattleCard card) { }

	public override void UpdateGodPhaseOutCounter(IBattleCard card, int leftTurns) { }

	public override void UpdateHpColor(IBattleCard card, BigNumber value) { }

	public override void UpdateHpColorGrey(IBattleCard card) { }

	public override void UpdateHpColorNormal(IBattleCard card) { }

	public override void UpdateHpValue(IBattleCard card, BigNumber value) { }

	public override void UpdatePhaseOutCounter(IBattleCard card, int leftTurns) { }

}

