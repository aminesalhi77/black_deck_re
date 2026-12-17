using System;

namespace BlackDeck.UI;

public class LanguageSelectionPopUpWindowData : WindowData
{
	public bool IsAllLangugesButton;

	public string CurrentLanguage;

	public Action<string> OnSelectLanguage;
}
