using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.UI;

public class GuildWarVictoryDefeatCardsPanel : BaseElement
{
	[SerializeField]
	private Transform[] cardsRoot;

	private readonly List<GuildWarVictoryDefeatCard> _items;

	public void Setup(IReadOnlyList<IDeckCard> targetDeckCards, Dictionary<string, ICardLevelProgress> progressValues)
	{
	}

	public override void ResetElement()
	{
	}
}
