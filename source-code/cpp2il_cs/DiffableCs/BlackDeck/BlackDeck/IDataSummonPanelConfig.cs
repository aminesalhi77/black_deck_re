namespace BlackDeck;

[NullableContext(1)]
public interface IDataSummonPanelConfig
{

	public IReadOnlyList<IDataSummonItem> Items
	{
		 get { } //Length: 0
	}

	public string Name
	{
		 get { } //Length: 0
	}

	public int Price
	{
		 get { } //Length: 0
	}

	public int Price10
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDataSummonItem> get_Items() { }

	public string get_Name() { }

	public int get_Price() { }

	public int get_Price10() { }

}

