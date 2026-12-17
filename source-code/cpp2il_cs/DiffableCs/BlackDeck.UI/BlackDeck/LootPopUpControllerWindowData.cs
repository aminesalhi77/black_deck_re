namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class LootPopUpControllerWindowData : WindowData
{
	private IReadOnlyList<IDataModelItem> _items; //Field offset: 0x10
	private int _level; //Field offset: 0x18

	public IReadOnlyList<IDataModelItem> Items
	{
		 get { } //Length: 8
	}

	public int Level
	{
		 get { } //Length: 8
	}

	public LootPopUpControllerWindowData(IReadOnlyList<IDataModelItem> items) { }

	public LootPopUpControllerWindowData(int level) { }

	public IReadOnlyList<IDataModelItem> get_Items() { }

	public int get_Level() { }

}

