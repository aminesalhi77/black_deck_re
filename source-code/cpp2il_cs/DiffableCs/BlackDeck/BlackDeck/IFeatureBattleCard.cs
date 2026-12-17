namespace BlackDeck;

[NullableContext(1)]
public interface IFeatureBattleCard
{

	public Sprite ElementShieldTexture
	{
		 get { } //Length: 0
	}

	public Sprite FireTexture
	{
		 get { } //Length: 0
	}

	public Sprite FrostTexture
	{
		 get { } //Length: 0
	}

	public Sprite GroundTexture
	{
		 get { } //Length: 0
	}

	public Sprite LightningTexture
	{
		 get { } //Length: 0
	}

	public Sprite PoisonTexture
	{
		 get { } //Length: 0
	}

	public void AddCard(IBattleCard card, RectTransform rectTransform, bool isDefault = true) { }

	public void AddCardUI(IBattleCard card, IBattleCardUI cardUI) { }

	public void DamageBubble(IBattleCard card, BigNumber damage, BattleCardUIDamageEffectType type) { }

	public void Deflect(IBattleCard card, BattleCardUIDeflectEffectType type) { }

	public void EnablePhaseOutCounter(IBattleCard card, bool isEnable) { }

	public Sprite get_ElementShieldTexture() { }

	public Sprite get_FireTexture() { }

	public Sprite get_FrostTexture() { }

	public Sprite get_GroundTexture() { }

	public Sprite get_LightningTexture() { }

	public Sprite get_PoisonTexture() { }

	public IBattleCard GetBattleCard(IDeckCard card) { }

	public IBattleCard GetCard(IBattleCardUI cardUI) { }

	public RectTransform GetCardRect(IBattleCard card) { }

	public IBattleCardUI GetCardUI(IBattleCard card) { }

	public void Hide(IBattleCard card) { }

	public bool IsActive(IBattleCard card) { }

	public bool IsCardShow(IBattleCard card) { }

	public bool IsHighlight(IBattleCard card) { }

	public bool IsInfoShow(IBattleCard card) { }

	public bool IsShieldShow(IBattleCard card) { }

	public void OnPressCard(IBattleCardUI cardUI) { }

	public void OnTapCard(IBattleCardUI cardUI) { }

	public void RemoveCard(IBattleCard card) { }

	public void SetAdResurrectTimer(IBattleCard card, float delay) { }

	public void SetAdResurrectVariants(IBattleCard card, String[] cards) { }

	public void SetCardActive(IBattleCard card) { }

	public void SetCardInactive(IBattleCard card) { }

	public void SetCardLight(IBattleCard card, bool isLeader) { }

	public void SetDeadStatusEffect(IBattleCard card) { }

	public void SetEffectTurns(IBattleCard card, int value) { }

	public void SetEffectValue(IBattleCard card, float value) { }

	public void SetHighlight(IBattleCard card) { }

	public void SetPatternIcon(IBattleCard card) { }

	public void SetStateInfo(IBattleCard card, bool state) { }

	public void SetStateShield(IBattleCard card, bool state) { }

	public void SetStatusEffect(IBattleCard card, AbilityType type) { }

	public void SetUnhighlight(IBattleCard card) { }

	public void SetupAttackTypeIcon(IBattleCard card) { }

	public void Show(IBattleCard card) { }

	public void ShowCardInfo(IDeckCard card) { }

	public void ShowCardInfo(IBattleCard card) { }

	public void StartDaggerSwing(IBattleCard card, IBattleCard targetCard) { }

	public void StatusEffectReset(IBattleCard card) { }

	public void StopDaggerSwing(IBattleCard card) { }

	public void UpdateAbilitiesIcons(IBattleCard card) { }

	public void UpdateCard(IBattleCard card) { }

	public void UpdateGodPhaseOutCounter(IBattleCard card, int leftDuration) { }

	public void UpdateHpColor(IBattleCard card, BigNumber value) { }

	public void UpdateHpColorGrey(IBattleCard card) { }

	public void UpdateHpColorNormal(IBattleCard card) { }

	public void UpdateHpValue(IBattleCard card, BigNumber value) { }

	public void UpdatePhaseOutCounter(IBattleCard card, int leftDuration) { }

}

