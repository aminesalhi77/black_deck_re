using UnityEngine;

namespace BlackDeck.UI;

public class FeaturedBigCard : BaseElement
{
	[SerializeField]
	private GameObject cardImageState;

	[SerializeField]
	private DownloadImage cardImage;

	[SerializeField]
	private Transform cardRoot;

	[SerializeField]
	private string cardWithEffectsPrefix;

	private (CardWithEffects?, CardWithEffectsCallback?) _cardWithEffects;

	public void Setup(IConfigCard configCard)
	{
	}

	public override void ResetElement()
	{
	}
}
