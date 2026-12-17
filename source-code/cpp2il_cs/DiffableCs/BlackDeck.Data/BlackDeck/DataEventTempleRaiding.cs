namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public sealed class DataEventTempleRaiding : IDataEventTempleRaiding, IDataEventBase, IEventBase
{
	[CompilerGenerated]
	private readonly string <Id>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly int <Stage>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly EventType <Type>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private readonly TileContent <Content>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IConfigTempleRaiding <Config>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IEnumerable<RectInt> <Items>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly Vector2Int <Cell>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private readonly IReadOnlyList<IDataModelItem> <Loot>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly int <ClosedTilesCounter>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly int <EmptyTilesCounter>k__BackingField; //Field offset: 0x4C
	[CompilerGenerated]
	private readonly int <StoneTilesCounter>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly int <RewardTilesCounter>k__BackingField; //Field offset: 0x54
	[CompilerGenerated]
	private readonly int <UnlockedStones>k__BackingField; //Field offset: 0x58

	public override Vector2Int Cell
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override int ClosedTilesCounter
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override IConfigTempleRaiding Config
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override TileContent Content
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override int EmptyTilesCounter
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override string Id
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override IEnumerable<RectInt> Items
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public override IReadOnlyList<IDataModelItem> Loot
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override int RewardTilesCounter
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override int Stage
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override int StoneTilesCounter
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override EventType Type
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override int UnlockedStones
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public DataEventTempleRaiding(string eventId, int stage, EventType type, IConfigTempleRaiding config, IEnumerable<RectInt> items, IDataModelTempleRaiding dataModel, int unlockedStones, TileContent tileContent, Vector2Int cell, IReadOnlyList<IDataModelItem> randomLoot = null) { }

	public DataEventTempleRaiding(string eventId, int stage, EventType type, IConfigTempleRaiding config, IEnumerable<RectInt> items, IDataModelTempleRaiding dataModel, int unlockedStones) { }

	public DataEventTempleRaiding(string eventId, int stage, EventType type, IConfigTempleRaiding config, IEnumerable<RectInt> items) { }

	public DataEventTempleRaiding(string eventId, int stage, EventType type, IConfigTempleRaiding config, IEnumerable<RectInt> items, IDataModelTempleRaiding dataModel, int unlockedStones, IReadOnlyList<IDataModelItem> randomLoot = null) { }

	[CompilerGenerated]
	public override Vector2Int get_Cell() { }

	[CompilerGenerated]
	public override int get_ClosedTilesCounter() { }

	[CompilerGenerated]
	public override IConfigTempleRaiding get_Config() { }

	[CompilerGenerated]
	public override TileContent get_Content() { }

	[CompilerGenerated]
	public override int get_EmptyTilesCounter() { }

	[CompilerGenerated]
	public override string get_Id() { }

	[CompilerGenerated]
	public override IEnumerable<RectInt> get_Items() { }

	[CompilerGenerated]
	public override IReadOnlyList<IDataModelItem> get_Loot() { }

	[CompilerGenerated]
	public override int get_RewardTilesCounter() { }

	[CompilerGenerated]
	public override int get_Stage() { }

	[CompilerGenerated]
	public override int get_StoneTilesCounter() { }

	[CompilerGenerated]
	public override EventType get_Type() { }

	[CompilerGenerated]
	public override int get_UnlockedStones() { }

}

