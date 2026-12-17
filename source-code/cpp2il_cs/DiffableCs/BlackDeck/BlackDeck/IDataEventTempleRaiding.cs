namespace BlackDeck;

[NullableContext(1)]
public interface IDataEventTempleRaiding : IDataEventBase, IEventBase
{
	[NullableContext(0)]
	internal enum EventType
	{
		Init = 0,
		Complete = 1,
		Exit = 2,
		Resume = 3,
		Outcome = 4,
	}

	[NullableContext(0)]
	internal enum TileContent
	{
		Empty = 0,
		RandomReward = 1,
		Stone = 2,
	}


	public Vector2Int Cell
	{
		 get { } //Length: 0
	}

	public int ClosedTilesCounter
	{
		 get { } //Length: 0
	}

	public IConfigTempleRaiding Config
	{
		 get { } //Length: 0
	}

	public TileContent Content
	{
		 get { } //Length: 0
	}

	public int EmptyTilesCounter
	{
		 get { } //Length: 0
	}

	public string Id
	{
		 get { } //Length: 0
	}

	public IEnumerable<RectInt> Items
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDataModelItem> Loot
	{
		 get { } //Length: 0
	}

	public int RewardTilesCounter
	{
		 get { } //Length: 0
	}

	public int Stage
	{
		 get { } //Length: 0
	}

	public int StoneTilesCounter
	{
		 get { } //Length: 0
	}

	public EventType Type
	{
		 get { } //Length: 0
	}

	public int UnlockedStones
	{
		 get { } //Length: 0
	}

	public Vector2Int get_Cell() { }

	public int get_ClosedTilesCounter() { }

	public IConfigTempleRaiding get_Config() { }

	public TileContent get_Content() { }

	public int get_EmptyTilesCounter() { }

	public string get_Id() { }

	public IEnumerable<RectInt> get_Items() { }

	public IReadOnlyList<IDataModelItem> get_Loot() { }

	public int get_RewardTilesCounter() { }

	public int get_Stage() { }

	public int get_StoneTilesCounter() { }

	public EventType get_Type() { }

	public int get_UnlockedStones() { }

}

