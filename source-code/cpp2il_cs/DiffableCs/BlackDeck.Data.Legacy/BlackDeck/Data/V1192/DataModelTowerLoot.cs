namespace BlackDeck.Data.V1192;

[Nullable(0)]
[NullableContext(1)]
public sealed class DataModelTowerLoot
{
	[CompilerGenerated]
	private List<DataModelItem> <GoldReward>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private List<DataModelItem> <ChestReward>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private List<DataModelItem> <ChestFinalReward>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private List<DataModelItem> <CheckPointReward>k__BackingField; //Field offset: 0x28

	[JsonProperty("p")]
	public private List<DataModelItem> CheckPointReward
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonProperty("f")]
	public private List<DataModelItem> ChestFinalReward
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonProperty("r")]
	public private List<DataModelItem> ChestReward
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonProperty("g")]
	public private List<DataModelItem> GoldReward
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonConstructor]
	public DataModelTowerLoot() { }

	public DataModelTowerLoot(IReadOnlyList<DataModelItem> goldRewards, IReadOnlyList<DataModelItem> chestRewards, IReadOnlyList<DataModelItem> chestFinalRewards, IReadOnlyList<DataModelItem> chestPointRewards) { }

	[CompilerGenerated]
	public List<DataModelItem> get_CheckPointReward() { }

	[CompilerGenerated]
	public List<DataModelItem> get_ChestFinalReward() { }

	[CompilerGenerated]
	public List<DataModelItem> get_ChestReward() { }

	[CompilerGenerated]
	public List<DataModelItem> get_GoldReward() { }

	[CompilerGenerated]
	private void set_CheckPointReward(List<DataModelItem> value) { }

	[CompilerGenerated]
	private void set_ChestFinalReward(List<DataModelItem> value) { }

	[CompilerGenerated]
	private void set_ChestReward(List<DataModelItem> value) { }

	[CompilerGenerated]
	private void set_GoldReward(List<DataModelItem> value) { }

}

