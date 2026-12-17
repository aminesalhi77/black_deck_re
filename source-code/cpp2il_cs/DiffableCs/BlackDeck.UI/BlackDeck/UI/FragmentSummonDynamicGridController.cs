namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class FragmentSummonDynamicGridController : ICustomCellSize
{
	private IReadOnlyList<IConfigCard> _cards; //Field offset: 0x10
	private bool _isLocked; //Field offset: 0x18
	private int _groupIndex; //Field offset: 0x1C
	private float _cellSize; //Field offset: 0x20

	public IReadOnlyList<IConfigCard> Cards
	{
		 get { } //Length: 8
	}

	public override float CellSize
	{
		 get { } //Length: 8
	}

	public int GroupIndex
	{
		 get { } //Length: 8
	}

	public bool IsLocked
	{
		 get { } //Length: 8
	}

	public FragmentSummonDynamicGridController(IReadOnlyList<IConfigCard> cards, int groupIndex, bool isLocked, float height) { }

	public IReadOnlyList<IConfigCard> get_Cards() { }

	public override float get_CellSize() { }

	public int get_GroupIndex() { }

	public bool get_IsLocked() { }

	public void UpdateController(IReadOnlyList<IConfigCard> cards) { }

}

