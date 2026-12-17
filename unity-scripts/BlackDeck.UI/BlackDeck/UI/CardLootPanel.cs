using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class CardLootPanel : PoolElement
{
	[SerializeField]
	private TMP_Text cardName;

	[SerializeField]
	private DownloadImage cardImage;

	[SerializeField]
	private PanelCardRarity cardRarity;

	[SerializeField]
	private RectTransform starsRect;

	[SerializeField]
	private ParticleSystem particleSystem;

	private ILocalization _localization;

	private IAssets _assets;

	private IUI _ui;

	private IFeatureCardCollection _featureCardCollection;

	private CardStarController? _cardStarController;

	private IConfigCard _card;

	public void OnClick()
	{
	}

	public override void OnCreate()
	{
	}

	public override void ResetElement()
	{
	}

	public void Setup(IConfigCard card, ParticleSystem.MinMaxGradient color)
	{
	}

	private void SetupStars(int rarity)
	{
	}

	private void ResetParticleSystem()
	{
	}
}
