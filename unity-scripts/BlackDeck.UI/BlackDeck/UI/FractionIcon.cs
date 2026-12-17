using UnityEngine;

namespace BlackDeck.UI;

public class FractionIcon : BaseElement
{
	[SerializeField]
	private DownloadImage fractionIcon;

	[SerializeField]
	private InfoElement fractionInfo;

	[Space]
	[SerializeField]
	private bool clickable;

	public void Setup(IDeckCard deckCard)
	{
	}

	public void Setup(ConfigEnums.FractionType fractionType)
	{
	}

	public override void ResetElement()
	{
	}
}
