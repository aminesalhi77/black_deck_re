using System;

namespace BlackDeck.UI;

public class ConfirmNamePopupData : WindowData
{
	public string Name;

	public Action<string> OnResult;
}
