namespace BlackDeck.UI;

[NullableContext(1)]
public interface ITopPanelWindow
{

	public ITopPanel TopPanel
	{
		 get { } //Length: 0
	}

	public ITopPanel get_TopPanel() { }

}

