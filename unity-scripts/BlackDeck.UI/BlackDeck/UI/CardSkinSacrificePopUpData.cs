using System;

namespace BlackDeck.UI;

public sealed class CardSkinSacrificePopUpData : WindowData
{
	public IDeckCard DeckCard { get; }

	public Action Callback { get; }

	public bool IsDontShowSacrificeCardSkins { get; }

	public CardSkinSacrificePopUpData(IDeckCard deckCard, Action callback, bool isDontShowSacrificeCardSkins)
	{
	}
}
