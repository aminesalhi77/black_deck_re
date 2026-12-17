using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class CardSkinInfoPanel : BaseElement
{
	[SerializeField]
	private CanvasGroup selfCanvasGroup;

	[SerializeField]
	private CanvasGroup notificationCanvasGroup;

	[SerializeField]
	private TMP_Text countText;

	private IFeatureCardSkins _featureCardSkins;

	public override void OnCreate()
	{
	}

	public override void ResetElement()
	{
	}

	public void Setup(IDeckCard deckCard, CardInfoViewMode viewMode)
	{
	}
}
