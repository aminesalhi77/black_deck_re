using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public sealed class CardSkinBigItem : BaseElement
{
	[SerializeField]
	private DownloadImage skinImage;

	[SerializeField]
	[Space]
	private Image borderRarityImage;

	[SerializeField]
	private Image hangerImage;

	[SerializeField]
	private Image glowImage;

	[SerializeField]
	[Space]
	private TMP_Text rarityText;

	private IFeatureCardSkins _featureCardSkins;

	private IConfigCardSkin _skinConfig;

	private ILocalization _localization;

	public override void OnCreate()
	{
	}

	public void Setup(IConfigCardSkin skinConfig)
	{
	}

	public void OnCardTap()
	{
	}

	public override void ResetElement()
	{
	}

	private void SetupSkinSprite(string spriteId)
	{
	}

	private void SetupColor(ConfigEnums.RarityType rarityType)
	{
	}
}
