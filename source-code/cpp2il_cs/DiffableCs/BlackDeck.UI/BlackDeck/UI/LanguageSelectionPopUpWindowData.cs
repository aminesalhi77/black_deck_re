namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class LanguageSelectionPopUpWindowData : WindowData
{
	public bool IsAllLangugesButton; //Field offset: 0x10
	public string CurrentLanguage; //Field offset: 0x18
	public Action<String> OnSelectLanguage; //Field offset: 0x20

	public LanguageSelectionPopUpWindowData() { }

}

