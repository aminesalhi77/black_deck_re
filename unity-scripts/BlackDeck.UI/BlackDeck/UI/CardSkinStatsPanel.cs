using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public sealed class CardSkinStatsPanel : BaseElement
{
	[SerializeField]
	private GameObject defaultState;

	[SerializeField]
	private GameObject skinState;

	[Space]
	[SerializeField]
	private TMP_Text skinNameText;

	[SerializeField]
	private Image skinBackImage;

	[Space]
	[SerializeField]
	private CardSkinItem cardSkinItem;

	[SerializeField]
	[Space]
	private CardSkinStaticParamPanel firstStatParamPanel;

	[SerializeField]
	private CardSkinStaticParamPanel secondStatParamPanel;

	[SerializeField]
	[Space]
	private TMP_Text ownedSkinsText;

	[SerializeField]
	[Space]
	private GameObject maxState;

	[SerializeField]
	private GameObject unlockButtonState;

	[SerializeField]
	private GameObject upgradeButtonState;

	[SerializeField]
	private GameObject assignButtonState;

	private IDeckCard _deckCard;

	private IConfigCardSkin _cardSkin;

	private IFeatureCardSkins _featureCardSkins;

	private IFeatureCodex _featureCodex;

	private ILocalization _localization;

	private bool _isDefaultSkin;

	private Action _buttonAction;

	public override void OnCreate()
	{
	}

	public override void ResetElement()
	{
	}

	public void SetupDefaultState(IDeckCard deckCard)
	{
	}

	public void SetupSkinState(IDeckCard deckCard, IConfigCardSkin cardSkin, ConfigEnums.CardSkinState cardSkinState)
	{
	}

	public void OnButtonClick()
	{
	}

	public void UpgradeCardSkinTap()
	{
	}

	public void UnlockCardSkinTap()
	{
	}

	public void AssignCardSkinTap()
	{
	}

	private void CardSkinButtonAction()
	{
	}

	private void DisableButtonStates()
	{
	}

	private void SetupStats(int level)
	{
	}

	private void SetupStatParamPanel(CardSkinStaticParamPanel paramPanel, ConfigEnums.AbilityStatsType statType, float value)
	{
	}
}
