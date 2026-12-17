using System.Collections.Generic;
using BlackDeck.UI;
using UnityEngine;

namespace BlackDeck.Features;

public class FeatureBattleCard : IFeatureBattleCard
{
	private readonly FeatureBattle _battle;

	private readonly IFeatureCardCollection _featureCardCollection;

	private readonly Dictionary<IBattleCard, IBattleCardUI> _cardsUI;

	private readonly Dictionary<IBattleCardUI, IBattleCard> _cards;

	private readonly HashSet<string> _classAbilityIcons;

	private IBattleCard _lastTapOnCard;

	public Sprite FireTexture => null;

	public Sprite FrostTexture => null;

	public Sprite LightningTexture => null;

	public Sprite PoisonTexture => null;

	public Sprite GroundTexture => null;

	public Sprite ElementShieldTexture => null;

	public FeatureBattleCard(FeatureBattle battle, IFeatureCardCollection featureCardCollection)
	{
	}

	~FeatureBattleCard()
	{
	}

	public void Reset()
	{
	}

	public IBattleCard GetCard(IBattleCardUI cardUI)
	{
		return null;
	}

	public IBattleCardUI GetCardUI(IBattleCard card)
	{
		return null;
	}

	public RectTransform GetCardRect(IBattleCard card)
	{
		return null;
	}

	public void AddCard(IBattleCard card, RectTransform rectTransform, bool isDefault = true)
	{
	}

	public void RemoveCard(IBattleCard card)
	{
	}

	public void UpdateCard(IBattleCard card)
	{
	}

	public void AddCardUI(IBattleCard card, IBattleCardUI cardUI)
	{
	}

	public void OnTapCard(IBattleCardUI cardUI)
	{
	}

	public void OnPressCard(IBattleCardUI cardUI)
	{
	}

	public void ShowCardInfo(IBattleCard card)
	{
	}

	public void ShowCardInfo(IDeckCard card)
	{
	}

	public IBattleCard GetBattleCard(IDeckCard card)
	{
		return null;
	}

	private void ShowCardInfo(IDeckCard deckCard, IBattleCard battleCard)
	{
	}

	private void CheckAvailableMove(IBattleCard battleCard, IBattleCardUI battleCardUI)
	{
	}

	private bool GetCheckCondition(IBattleCard battleCard, ConfigEnums.BattleTeamType teamType)
	{
		return false;
	}

	private void ActiveTeamCards(IBattleCard battleCard, ConfigEnums.BattleTeamType teamType, bool isAllies = false)
	{
	}

	private void ResetAvailableMove()
	{
	}

	public void SetStatusEffect(IBattleCard card, ConfigEnums.AbilityType type)
	{
	}

	public void SetDeadStatusEffect(IBattleCard card)
	{
	}

	public void SetEffectValue(IBattleCard card, float value)
	{
	}

	public void StatusEffectReset(IBattleCard card)
	{
	}

	public void SetEffectTurns(IBattleCard card, int value)
	{
	}

	public void DamageBubble(IBattleCard card, BigNumber damage, BattleCardUIDamageEffectType type)
	{
	}

	public void Deflect(IBattleCard card, BattleCardUIDeflectEffectType type)
	{
	}

	public void StartDaggerSwing(IBattleCard card, IBattleCard targetCard)
	{
	}

	public void StopDaggerSwing(IBattleCard card)
	{
	}

	public void SetupAttackTypeIcon(IBattleCard card)
	{
	}

	public void SetPatternIcon(IBattleCard card)
	{
	}

	public void SetCardLight(IBattleCard card, bool isLeader)
	{
	}

	public void UpdateHpValue(IBattleCard card, BigNumber value)
	{
	}

	public void UpdateHpColor(IBattleCard card, BigNumber value)
	{
	}

	public void UpdateHpColorGrey(IBattleCard card)
	{
	}

	public void UpdateHpColorNormal(IBattleCard card)
	{
	}

	public void EnablePhaseOutCounter(IBattleCard card, bool isEnable)
	{
	}

	public void UpdatePhaseOutCounter(IBattleCard card, int leftTurns)
	{
	}

	public void EnableGodPhaseOutCounter(IBattleCard card, bool isEnable)
	{
	}

	public void UpdateGodPhaseOutCounter(IBattleCard card, int leftTurns)
	{
	}

	public bool IsInfoShow(IBattleCard card)
	{
		return false;
	}

	public void SetStateInfo(IBattleCard card, bool state)
	{
	}

	public void SetAdResurrectTimer(IBattleCard card, float delay)
	{
	}

	public void SetAdResurrectVariants(IBattleCard card, string[] cards)
	{
	}

	public bool IsShieldShow(IBattleCard card)
	{
		return false;
	}

	public void SetStateShield(IBattleCard card, bool state)
	{
	}

	public bool IsCardShow(IBattleCard card)
	{
		return false;
	}

	public void Show(IBattleCard card)
	{
	}

	public void Hide(IBattleCard card)
	{
	}

	public bool IsHighlight(IBattleCard card)
	{
		return false;
	}

	public void SetHighlight(IBattleCard card)
	{
	}

	public void SetUnhighlight(IBattleCard card)
	{
	}

	public bool IsActive(IBattleCard card)
	{
		return false;
	}

	public void SetCardActive(IBattleCard card)
	{
	}

	public void SetCardInactive(IBattleCard card)
	{
	}

	public void UpdateAbilitiesIcons(IBattleCard card)
	{
	}

	private bool IsClassAbilityIcon(BattleCardUIAbilityIconData abilityIconData)
	{
		return false;
	}
}
