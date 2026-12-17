using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.UI;

public class GuildWarGodVictoryDefeatCardsPanel : BaseElement
{
	[SerializeField]
	private List<GodCard> cards;

	public void Setup(IReadOnlyList<IDeckCard> targetDeckCards)
	{
	}

	public override void ResetElement()
	{
	}
}
