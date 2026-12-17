using UnityEngine;

namespace BlackDeck.UI;

public class TransitionCardInfo : BaseElement
{
	[SerializeField]
	private DownloadImage cardImage;

	[SerializeField]
	private PanelCardRarity rarityFrame;

	private IConfigCard _cardConfig;

	private IDeckCard _deckCard;

	public void Setup(IConfigCard cardConfig)
	{
	}

	public override void ResetElement()
	{
	}

	public void OnCardClick()
	{
	}
}
