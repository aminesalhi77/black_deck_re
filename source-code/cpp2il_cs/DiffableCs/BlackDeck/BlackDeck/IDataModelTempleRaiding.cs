namespace BlackDeck;

[NullableContext(1)]
public interface IDataModelTempleRaiding
{

	public int ClosedTilesCounter
	{
		 get { } //Length: 0
	}

	public int EmptyTilesCounter
	{
		 get { } //Length: 0
	}

	public IReadOnlyCollection<Boolean> Field
	{
		 get { } //Length: 0
	}

	public string Id
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDataModelTempleRaidingItem> Items
	{
		 get { } //Length: 0
	}

	public int Level
	{
		 get { } //Length: 0
	}

	public int RewardTilesCounter
	{
		 get { } //Length: 0
	}

	public int StoneTilesCounter
	{
		 get { } //Length: 0
	}

	public int get_ClosedTilesCounter() { }

	public int get_EmptyTilesCounter() { }

	public IReadOnlyCollection<Boolean> get_Field() { }

	public string get_Id() { }

	public IReadOnlyList<IDataModelTempleRaidingItem> get_Items() { }

	public int get_Level() { }

	public int get_RewardTilesCounter() { }

	public int get_StoneTilesCounter() { }

}

