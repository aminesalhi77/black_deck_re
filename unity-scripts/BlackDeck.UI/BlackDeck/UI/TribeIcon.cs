using UnityEngine;

namespace BlackDeck.UI;

public class TribeIcon : BaseElement
{
	[SerializeField]
	private DownloadImage icon;

	private IDeckCard _deckCard;

	public void Setup(IDeckCard deckCard)
	{
	}

	public override void ResetElement()
	{
	}

	public void OnTap()
	{
	}
}
