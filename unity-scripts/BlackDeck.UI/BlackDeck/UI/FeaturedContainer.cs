using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.UI;

public class FeaturedContainer : BaseElement
{
	[SerializeField]
	private GameObject bigCardState;

	[SerializeField]
	private FeaturedBigCard featuredBigCard;

	[SerializeField]
	private SummonCardInfoPanel summonCardInfoPanel;

	[SerializeField]
	private Transform leftCardsRoot;

	[SerializeField]
	private Transform rightCardsRoot;

	[SerializeField]
	private int cardsBlockCount;

	private readonly Queue<CardFakeUI> _cards;

	private IDeckCard _mainCard;

	private int _mainCardIndex;

	public void Setup(IEnumerable<IConfigCard> cards, bool is3DChip)
	{
	}

	public override void ResetElement()
	{
	}

	public void OnCardBigTap()
	{
	}

	private void OnCardTap(IDeckCard deckCard)
	{
	}
}
