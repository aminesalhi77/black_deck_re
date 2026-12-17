namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class TableCell : PoolElement
{
	[SerializeField]
	private TMP_Text content; //Field offset: 0x50
	[SerializeField]
	private Image background; //Field offset: 0x58

	public TableCell() { }

	public void Setup(string text, Color color) { }

}

