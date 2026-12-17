namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class TopPanelBarItem : BaseElement
{
	[SerializeField]
	private TopBarItem type; //Field offset: 0x30
	[SerializeField]
	private TMP_Text countText; //Field offset: 0x38

	public TopBarItem Type
	{
		 get { } //Length: 8
	}

	public TopPanelBarItem() { }

	public TopBarItem get_Type() { }

	public void Setup(string countText) { }

}

