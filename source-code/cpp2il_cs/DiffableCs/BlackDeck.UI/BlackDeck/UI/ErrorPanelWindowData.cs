namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class ErrorPanelWindowData : WindowData
{
	public string Text; //Field offset: 0x10
	public bool Localize; //Field offset: 0x18
	public Action OnClose; //Field offset: 0x20
	public float Size; //Field offset: 0x28
	public bool IsAnimated; //Field offset: 0x2C

	public ErrorPanelWindowData(string text, bool localize, Action onClose, float size = 600, bool isAnimated = true) { }

}

