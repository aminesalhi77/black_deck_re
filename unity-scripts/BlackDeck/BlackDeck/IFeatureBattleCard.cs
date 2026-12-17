using UnityEngine;

namespace BlackDeck;

public interface IFeatureBattleCard
{
	Sprite FireTexture { get; }

	Sprite FrostTexture { get; }

	Sprite LightningTexture { get; }

	Sprite PoisonTexture { get; }

	Sprite GroundTexture { get; }

	Sprite ElementShieldTexture { get; }

	IBattleCard GetCard(IBattleCardUI cardUI);

	IBattleCardUI GetCardUI(IBattleCard card);

	RectTransform GetCardRect(IBattleCard card);

	void AddCard(IBattleCard card, RectTransform rectTransform, bool isDefault = true);

	void RemoveCard(IBattleCard card);

	void UpdateCard(IBattleCard card);

	void AddCardUI(IBattleCard card, IBattleCardUI cardUI);

	void OnTapCard(IBattleCardUI cardUI);

	void OnPressCard(IBattleCardUI cardUI);

	void SetStatusEffect(IBattleCard card, ConfigEnums.AbilityType type);

	void SetDeadStatusEffect(IBattleCard card);

	void SetEffectValue(IBattleCard card, float value);

	void StatusEffectReset(IBattleCard card);

	void SetEffectTurns(IBattleCard card, int value);

	void DamageBubble(IBattleCard card, BigNumber damage, BattleCardUIDamageEffectType type);

	void Deflect(IBattleCard card, BattleCardUIDeflectEffectType type);

	void StartDaggerSwing(IBattleCard card, IBattleCard targetCard);

	void StopDaggerSwing(IBattleCard card);

	void SetupAttackTypeIcon(IBattleCard card);

	void SetPatternIcon(IBattleCard card);

	void SetCardLight(IBattleCard card, bool isLeader);

	void UpdateHpValue(IBattleCard card, BigNumber value);

	void UpdateHpColor(IBattleCard card, BigNumber value);

	void UpdateHpColorGrey(IBattleCard card);

	void UpdateHpColorNormal(IBattleCard card);

	void EnablePhaseOutCounter(IBattleCard card, bool isEnable);

	void UpdatePhaseOutCounter(IBattleCard card, int leftDuration);

	void UpdateGodPhaseOutCounter(IBattleCard card, int leftDuration);

	bool IsInfoShow(IBattleCard card);

	void SetStateInfo(IBattleCard card, bool state);

	void SetAdResurrectTimer(IBattleCard card, float delay);

	void SetAdResurrectVariants(IBattleCard card, string[] cards);

	bool IsShieldShow(IBattleCard card);

	void SetStateShield(IBattleCard card, bool state);

	bool IsCardShow(IBattleCard card);

	void Show(IBattleCard card);

	void Hide(IBattleCard card);

	bool IsHighlight(IBattleCard card);

	void SetHighlight(IBattleCard card);

	void SetUnhighlight(IBattleCard card);

	bool IsActive(IBattleCard card);

	void SetCardActive(IBattleCard card);

	void SetCardInactive(IBattleCard card);

	void ShowCardInfo(IBattleCard card);

	void ShowCardInfo(IDeckCard card);

	IBattleCard GetBattleCard(IDeckCard card);

	void UpdateAbilitiesIcons(IBattleCard card);
}
