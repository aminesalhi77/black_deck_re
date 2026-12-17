using BlackDeck.UI;

namespace BlackDeck;

public class InfoWindowData : WindowData
{
	private string _label;

	private string _info;

	private bool _localize;

	public string Label => null;

	public string Info => null;

	public bool Localize => false;

	public InfoWindowData(string label, string info, bool localize)
	{
	}
}
