using UnityEngine;

namespace BlackDeck.UI;

public sealed class CardSkinPanel : PoolElement
{
	[SerializeField]
	private GameObject openState;

	[SerializeField]
	private GameObject closeState;

	[Space]
	[SerializeField]
	private GameObject unSelectSkinButton;

	[SerializeField]
	private GameObject selectSkinButton;

	[SerializeField]
	[Space]
	private RectTransform lockButtonRect;

	[Space]
	[SerializeField]
	private CardSkinStatsPanel statsPanel;

	[Space]
	[SerializeField]
	private GameObject highlightState;

	private IFeatureCardSkins _featureCardSkins;

	private IDeckCard _deckCard;

	private IConfigCardSkin _cardSkin;

	private bool _isDefaultSkin;

	public override void OnCreate()
	{
	}

	public override void ResetElement()
	{
	}

	public void SetupDefaultSkinPanel(IDeckCard deckCard)
	{
	}

	public void SetupSkinPanel(IDeckCard deckCard, IConfigCardSkin cardSkin)
	{
	}

	public void RefreshPanel(bool isDefault)
	{
	}

	public void SelectCardSkinTap()
	{
	}

	public void UnlockCardSkinTap()
	{
	}
}
