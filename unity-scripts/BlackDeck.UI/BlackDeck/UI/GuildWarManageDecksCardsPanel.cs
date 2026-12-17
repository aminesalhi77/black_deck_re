using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.UI;

public class GuildWarManageDecksCardsPanel : BaseElement
{
	[SerializeField]
	private GameObject godCardsState;

	[SerializeField]
	private GameObject cardsState;

	[SerializeField]
	private List<GodCard> godCards;

	[SerializeField]
	private List<SimpleCard> cards;

	public void Setup(IReadOnlyList<IDeckCard> targetDeckCards, bool isGods)
	{
	}

	private void SetupGodCards(IReadOnlyList<IDeckCard> targetDeckCards)
	{
	}

	private void SetupCards(IReadOnlyList<IDeckCard> targetDeckCards)
	{
	}

	public override void ResetElement()
	{
	}
}
