namespace BlackDeck.UI;

public class TabInfo
{
	public int Index; //Field offset: 0x10
	[Nullable(1)]
	public ITabInfoPayload Payload; //Field offset: 0x18

	public TabInfo() { }

}

