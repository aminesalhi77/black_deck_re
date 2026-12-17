namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class BattleCardUILogic : IBattleCardUILogic
{
	private readonly BattleCardUI _ui; //Field offset: 0x10
	[CompilerGenerated]
	private bool <IsInfoShow>k__BackingField; //Field offset: 0x18
	private Tween _infoPanelTween; //Field offset: 0x20
	[CompilerGenerated]
	private bool <IsShieldShow>k__BackingField; //Field offset: 0x28
	private Tween _shieldTween; //Field offset: 0x30
	[CompilerGenerated]
	private bool <IsCardShow>k__BackingField; //Field offset: 0x38
	private Tween _fadeCardTween; //Field offset: 0x40
	private Tween _adResurrectTween; //Field offset: 0x48
	[CompilerGenerated]
	private bool <IsHighlight>k__BackingField; //Field offset: 0x50
	private Tween _lightTween; //Field offset: 0x58
	[CompilerGenerated]
	private bool <IsActive>k__BackingField; //Field offset: 0x60
	private Tween _blockTween; //Field offset: 0x68
	private Tween _blockShadowTween; //Field offset: 0x70

	public private override bool IsActive
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	public private override bool IsCardShow
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	public private override bool IsHighlight
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	public private override bool IsInfoShow
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	public private override bool IsShieldShow
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	public BattleCardUILogic(BattleCardUI ui) { }

	[CompilerGenerated]
	private void <SetAdResurrectTimer>b__43_0() { }

	[CompilerGenerated]
	private void <SetHighlight>g__Action1|50_0() { }

	[CompilerGenerated]
	private void <SetHighlight>g__Action2|50_1() { }

	[CompilerGenerated]
	private void <SetHighlight>g__Action3|50_2() { }

	public override void EnableGodPhaseOutCounter(bool isEnable) { }

	public override void EnablePhaseOutCounter(bool isEnable) { }

	[CompilerGenerated]
	public override bool get_IsActive() { }

	[CompilerGenerated]
	public override bool get_IsCardShow() { }

	[CompilerGenerated]
	public override bool get_IsHighlight() { }

	[CompilerGenerated]
	public override bool get_IsInfoShow() { }

	[CompilerGenerated]
	public override bool get_IsShieldShow() { }

	public override void Hide() { }

	private void HideInfo() { }

	private void HideShield() { }

	private void ResetBlockCard() { }

	private void ResetBlockInBattleCard() { }

	public void ResetElement() { }

	private void ResetFadeCard() { }

	private void ResetInfoPanel() { }

	private void ResetLight() { }

	private void ResetShield() { }

	[CompilerGenerated]
	private void set_IsActive(bool value) { }

	[CompilerGenerated]
	private void set_IsCardShow(bool value) { }

	[CompilerGenerated]
	private void set_IsHighlight(bool value) { }

	[CompilerGenerated]
	private void set_IsInfoShow(bool value) { }

	[CompilerGenerated]
	private void set_IsShieldShow(bool value) { }

	public override void SetAdResurrectTimer(float delay) { }

	public override void SetAdResurrectVariants(String[] cards) { }

	public override void SetCardActive() { }

	public override void SetCardInactive() { }

	public override void SetCardLight(bool isLeader) { }

	public override void SetHighlight() { }

	public override void SetPatternIcon(AttackPattern attackPattern, int targetCount) { }

	public override void SetStateInfo(bool state) { }

	public override void SetStateShield(bool state) { }

	public override void SetUnhighlight() { }

	public override void SetupAttackTypeIcon(string effectName, string attackTypeName, IReadOnlyList<String> effects) { }

	public override void Show() { }

	public override void ShowBlockInBattle() { }

	private void ShowInfo() { }

	private void ShowShield() { }

	private void StopBlockCard() { }

	private void StopFadeCard() { }

	private void StopInfoPanel() { }

	private void StopLight() { }

	private void StopShieldTween() { }

	public override void UpdateAbilitiesIcons(IReadOnlyList<IBattleCardUIAbilityIconData> abilitiesIcons) { }

	public override void UpdateGodPhaseOutCounter(int leftTurns) { }

	public override void UpdateHpColor(BigNumber value, CardTypes cardType) { }

	public override void UpdateHpColorGrey() { }

	public override void UpdateHpColorNormal() { }

	public override void UpdateHpValue(BigNumber value) { }

	public override void UpdatePhaseOutCounter(int leftTurns) { }

}

