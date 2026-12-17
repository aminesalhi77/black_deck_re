using System;

namespace BlackDeck.UI;

public class ErrorPanelWindowData : WindowData
{
	public string Text;

	public bool Localize;

	public Action OnClose;

	public float Size;

	public bool IsAnimated;

	public ErrorPanelWindowData(string text, bool localize, Action onClose, float size = 600f, bool isAnimated = true)
	{
	}
}
