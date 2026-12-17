using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class OfferCardSkinState : BaseElement
{
	[SerializeField]
	private CardSkinNamePanel namePanel;

	[SerializeField]
	private CardSkinBigItem cardSkinBigItem;

	[Space]
	[SerializeField]
	private TMP_Text firstStatText;

	[SerializeField]
	private TMP_Text secondStatText;

	private ILocalization _localization;

	private IFeatureCardSkins _featureCardSkins;

	public override void OnCreate()
	{
	}

	public void Setup(IConfigCardSkin skinConfig)
	{
	}

	public override void ResetElement()
	{
	}

	private void SetupStatText(TMP_Text statText, ConfigEnums.AbilityStatsType statType, float statValue)
	{
	}
}
