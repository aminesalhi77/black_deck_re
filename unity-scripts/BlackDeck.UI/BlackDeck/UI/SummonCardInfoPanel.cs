using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class SummonCardInfoPanel : BaseElement
{
	[SerializeField]
	private GameObject? newLabelState;

	[SerializeField]
	private RectTransform starsRect;

	[SerializeField]
	private TMP_Text cardNameText;

	[SerializeField]
	private RarityLabelPanel rarityLabelPanel;

	[SerializeField]
	private CardStarController? _cardStarController;

	private IFeatureTimer _featureTimer;

	private bool _isUsingCustomStarController;

	public void Setup(IConfigCard configCard, bool isRarityLabel)
	{
	}

	public override void OnCreate()
	{
	}

	public void SetupStars(int rarity, int maxRarity = 6)
	{
	}

	public override void ResetElement()
	{
	}
}
