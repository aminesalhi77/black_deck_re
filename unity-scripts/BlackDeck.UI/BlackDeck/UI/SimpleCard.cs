using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class SimpleCard : BaseElement
{
	[SerializeField]
	private DownloadImage cardIcon;

	[SerializeField]
	private Image heroFrameImage;

	[SerializeField]
	private GameObject cardRoot;

	[SerializeField]
	private EmptyCard emptyCard;

	private IDeckCard _deckCard;

	public void Setup(IDeckCard deckCard)
	{
	}

	public override void ResetElement()
	{
	}

	public void OnClickHandler()
	{
	}
}
