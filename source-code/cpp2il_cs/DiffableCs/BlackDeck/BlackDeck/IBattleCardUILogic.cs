namespace BlackDeck;

[NullableContext(1)]
public interface IBattleCardUILogic
{

	public bool IsActive
	{
		 get { } //Length: 0
	}

	public bool IsCardShow
	{
		 get { } //Length: 0
	}

	public bool IsHighlight
	{
		 get { } //Length: 0
	}

	public bool IsInfoShow
	{
		 get { } //Length: 0
	}

	public bool IsShieldShow
	{
		 get { } //Length: 0
	}

	public void EnableGodPhaseOutCounter(bool isEnable) { }

	public void EnablePhaseOutCounter(bool isEnable) { }

	public bool get_IsActive() { }

	public bool get_IsCardShow() { }

	public bool get_IsHighlight() { }

	public bool get_IsInfoShow() { }

	public bool get_IsShieldShow() { }

	public void Hide() { }

	public void SetAdResurrectTimer(float delay) { }

	public void SetAdResurrectVariants(String[] cards) { }

	public void SetCardActive() { }

	public void SetCardInactive() { }

	public void SetCardLight(bool isLeader) { }

	public void SetHighlight() { }

	public void SetPatternIcon(AttackPattern attackPattern, int targetCount) { }

	public void SetStateInfo(bool state) { }

	public void SetStateShield(bool state) { }

	public void SetUnhighlight() { }

	public void SetupAttackTypeIcon(string effectName, string attackTypeName, IReadOnlyList<String> effects) { }

	public void Show() { }

	public void ShowBlockInBattle() { }

	public void UpdateAbilitiesIcons(IReadOnlyList<IBattleCardUIAbilityIconData> abilitiesIcons) { }

	public void UpdateGodPhaseOutCounter(int leftDuration) { }

	public void UpdateHpColor(BigNumber value, CardTypes cardType) { }

	public void UpdateHpColorGrey() { }

	public void UpdateHpColorNormal() { }

	public void UpdateHpValue(BigNumber value) { }

	public void UpdatePhaseOutCounter(int leftDuration) { }

}

