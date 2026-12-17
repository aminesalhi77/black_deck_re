namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
[ProtoContract]
public sealed class DataModelTempleRaiding : DataModelBase, IDataModelTempleRaiding
{
	[CompilerGenerated]
	private string <Id>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private int <Level>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private List<Boolean> <Field>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private List<DataModelTempleRaidingItem> <Items>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private int <ClosedTilesCounter>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private int <EmptyTilesCounter>k__BackingField; //Field offset: 0x34
	[CompilerGenerated]
	private int <StoneTilesCounter>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private int <RewardTilesCounter>k__BackingField; //Field offset: 0x3C

	private override IReadOnlyCollection<Boolean> BlackDeck.IDataModelTempleRaiding.Field
	{
		private get { } //Length: 8
	}

	private override IReadOnlyList<IDataModelTempleRaidingItem> BlackDeck.IDataModelTempleRaiding.Items
	{
		private get { } //Length: 8
	}

	[JsonProperty("closed_tiles")]
	public internal override int ClosedTilesCounter
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(6, Name = "ClosedTilesCounter")]
	public int ClosedTilesCounterProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonProperty("empty_tiles")]
	public internal override int EmptyTilesCounter
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(5, Name = "EmptyTilesCounter")]
	public int EmptyTilesCounterProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonProperty("field")]
	public internal List<Boolean> Field
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(3, Name = "Field")]
	public List<Boolean> FieldProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonProperty("id")]
	public internal override string Id
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(1, Name = "Id")]
	public string IdProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonProperty("items")]
	public internal List<DataModelTempleRaidingItem> Items
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(4, Name = "Items")]
	public List<DataModelTempleRaidingItem> ItemsProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonProperty("level")]
	public internal override int Level
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(2, Name = "Level")]
	public int LevelProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonProperty("reward_tiles")]
	public internal override int RewardTilesCounter
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(8, Name = "RewardTilesCounter")]
	public int RewardTilesCounterProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonProperty("stones_tiles")]
	public internal override int StoneTilesCounter
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(7, Name = "StoneTilesCounter")]
	public int StoneTilesCounterProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonConstructor]
	public DataModelTempleRaiding() { }

	private override IReadOnlyCollection<Boolean> BlackDeck.IDataModelTempleRaiding.get_Field() { }

	private override IReadOnlyList<IDataModelTempleRaidingItem> BlackDeck.IDataModelTempleRaiding.get_Items() { }

	[CompilerGenerated]
	public override int get_ClosedTilesCounter() { }

	public int get_ClosedTilesCounterProto() { }

	[CompilerGenerated]
	public override int get_EmptyTilesCounter() { }

	public int get_EmptyTilesCounterProto() { }

	[CompilerGenerated]
	public List<Boolean> get_Field() { }

	public List<Boolean> get_FieldProto() { }

	[CompilerGenerated]
	public override string get_Id() { }

	public string get_IdProto() { }

	[CompilerGenerated]
	public List<DataModelTempleRaidingItem> get_Items() { }

	public List<DataModelTempleRaidingItem> get_ItemsProto() { }

	[CompilerGenerated]
	public override int get_Level() { }

	public int get_LevelProto() { }

	[CompilerGenerated]
	public override int get_RewardTilesCounter() { }

	public int get_RewardTilesCounterProto() { }

	[CompilerGenerated]
	public override int get_StoneTilesCounter() { }

	public int get_StoneTilesCounterProto() { }

	[CompilerGenerated]
	internal void set_ClosedTilesCounter(int value) { }

	public void set_ClosedTilesCounterProto(int value) { }

	[CompilerGenerated]
	internal void set_EmptyTilesCounter(int value) { }

	public void set_EmptyTilesCounterProto(int value) { }

	[CompilerGenerated]
	internal void set_Field(List<Boolean> value) { }

	public void set_FieldProto(List<Boolean> value) { }

	[CompilerGenerated]
	internal void set_Id(string value) { }

	public void set_IdProto(string value) { }

	[CompilerGenerated]
	internal void set_Items(List<DataModelTempleRaidingItem> value) { }

	public void set_ItemsProto(List<DataModelTempleRaidingItem> value) { }

	[CompilerGenerated]
	internal void set_Level(int value) { }

	public void set_LevelProto(int value) { }

	[CompilerGenerated]
	internal void set_RewardTilesCounter(int value) { }

	public void set_RewardTilesCounterProto(int value) { }

	[CompilerGenerated]
	internal void set_StoneTilesCounter(int value) { }

	public void set_StoneTilesCounterProto(int value) { }

}

