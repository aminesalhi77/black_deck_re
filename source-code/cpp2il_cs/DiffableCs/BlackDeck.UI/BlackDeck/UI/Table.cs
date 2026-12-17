namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class Table : MonoBehaviour, ILayoutElement
{
	private readonly List<TableCell> _cells; //Field offset: 0x20
	[SerializeField]
	private Vector2 defaultCellSize; //Field offset: 0x28
	[SerializeField]
	private Vector2 fixedTableSize; //Field offset: 0x30
	[SerializeField]
	private Color[] rowColors; //Field offset: 0x38
	[SerializeField]
	private Color[] columnColors; //Field offset: 0x40
	private Vector2 _size; //Field offset: 0x48
	private Vector2 _cellSize; //Field offset: 0x50

	public override float flexibleHeight
	{
		 get { } //Length: 8
	}

	public override float flexibleWidth
	{
		 get { } //Length: 8
	}

	public override int layoutPriority
	{
		 get { } //Length: 8
	}

	public override float minHeight
	{
		 get { } //Length: 8
	}

	public override float minWidth
	{
		 get { } //Length: 8
	}

	public override float preferredHeight
	{
		 get { } //Length: 8
	}

	public override float preferredWidth
	{
		 get { } //Length: 8
	}

	public Table() { }

	public override void CalculateLayoutInputHorizontal() { }

	public override void CalculateLayoutInputVertical() { }

	public void Clear() { }

	public override float get_flexibleHeight() { }

	public override float get_flexibleWidth() { }

	public override int get_layoutPriority() { }

	public override float get_minHeight() { }

	public override float get_minWidth() { }

	public override float get_preferredHeight() { }

	public override float get_preferredWidth() { }

	public void Setup(String[2] data) { }

}

