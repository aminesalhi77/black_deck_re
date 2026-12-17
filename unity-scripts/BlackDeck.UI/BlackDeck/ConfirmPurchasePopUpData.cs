using System;
using System.Collections.Generic;
using BlackDeck.UI;

namespace BlackDeck;

public class ConfirmPurchasePopUpData : WindowData
{
	public string Label { get; }

	public string Text { get; }

	public bool Localize { get; }

	public List<string> AddText { get; }

	public bool CloseEverywhere { get; }

	public List<ConfirmPurchasePopUpBTN> BTNs { get; }

	public string SpriteName { get; }

	public float SpriteSize { get; }

	public Action CloseCallback { get; }

	public ConfirmPurchasePopUpData(string label, string text, bool localize, List<string> addText, bool closeEverywhere, List<ConfirmPurchasePopUpBTN> BTNs, string spriteName, float spriteSize = 250f, Action closeCallback = null)
	{
	}
}
