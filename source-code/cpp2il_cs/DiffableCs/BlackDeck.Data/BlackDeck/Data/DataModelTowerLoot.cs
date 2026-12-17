namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
[ProtoContract]
public sealed class DataModelTowerLoot : DataModelBase, IDataModelTowerLoot
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<DataModelItem, DataModelItem> <>9__1_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<DataModelItem, DataModelItem> <>9__3_0; //Field offset: 0x10
		[Nullable(0)]
		public static Func<DataModelItem, DataModelItem> <>9__5_0; //Field offset: 0x18
		[Nullable(0)]
		public static Func<DataModelItem, DataModelItem> <>9__7_0; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal DataModelItem <BlackDeck.IDataModelTowerLoot.get_GetCheckPointReward>b__7_0(DataModelItem reward) { }

		[NullableContext(0)]
		internal DataModelItem <BlackDeck.IDataModelTowerLoot.get_GetChestFinalReward>b__5_0(DataModelItem reward) { }

		[NullableContext(0)]
		internal DataModelItem <BlackDeck.IDataModelTowerLoot.get_GetChestReward>b__3_0(DataModelItem reward) { }

		[NullableContext(0)]
		internal DataModelItem <BlackDeck.IDataModelTowerLoot.get_GetGoldReward>b__1_0(DataModelItem reward) { }

	}

	[CompilerGenerated]
	private List<DataModelItem> <GoldReward>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private List<DataModelItem> <ChestReward>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private List<DataModelItem> <ChestFinalReward>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private List<DataModelItem> <CheckPointReward>k__BackingField; //Field offset: 0x28

	[JsonIgnore]
	private override IReadOnlyList<IDataModelItem> BlackDeck.IDataModelTowerLoot.GetCheckPointReward
	{
		private get { } //Length: 288
	}

	[JsonIgnore]
	private override IReadOnlyList<IDataModelItem> BlackDeck.IDataModelTowerLoot.GetChestFinalReward
	{
		private get { } //Length: 288
	}

	[JsonIgnore]
	private override IReadOnlyList<IDataModelItem> BlackDeck.IDataModelTowerLoot.GetChestReward
	{
		private get { } //Length: 288
	}

	[JsonIgnore]
	private override IReadOnlyList<IDataModelItem> BlackDeck.IDataModelTowerLoot.GetGoldReward
	{
		private get { } //Length: 288
	}

	[JsonProperty("p")]
	public private List<DataModelItem> CheckPointReward
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(4, Name = "CheckPointReward")]
	public List<DataModelItem> CheckPointRewardProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonProperty("f")]
	public private List<DataModelItem> ChestFinalReward
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(3, Name = "ChestFinalReward")]
	public List<DataModelItem> ChestFinalRewardProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonProperty("r")]
	public private List<DataModelItem> ChestReward
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(2, Name = "ChestReward")]
	public List<DataModelItem> ChestRewardProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonProperty("g")]
	public private List<DataModelItem> GoldReward
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(1, Name = "GoldReward")]
	public List<DataModelItem> GoldRewardProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public DataModelTowerLoot(IReadOnlyList<DataModelItem> goldRewards, IReadOnlyList<DataModelItem> chestRewards, IReadOnlyList<DataModelItem> chestFinalRewards, IReadOnlyList<DataModelItem> chestPointRewards) { }

	[JsonConstructor]
	public DataModelTowerLoot() { }

	private override IReadOnlyList<IDataModelItem> BlackDeck.IDataModelTowerLoot.get_GetCheckPointReward() { }

	private override IReadOnlyList<IDataModelItem> BlackDeck.IDataModelTowerLoot.get_GetChestFinalReward() { }

	private override IReadOnlyList<IDataModelItem> BlackDeck.IDataModelTowerLoot.get_GetChestReward() { }

	private override IReadOnlyList<IDataModelItem> BlackDeck.IDataModelTowerLoot.get_GetGoldReward() { }

	[CompilerGenerated]
	public List<DataModelItem> get_CheckPointReward() { }

	public List<DataModelItem> get_CheckPointRewardProto() { }

	[CompilerGenerated]
	public List<DataModelItem> get_ChestFinalReward() { }

	public List<DataModelItem> get_ChestFinalRewardProto() { }

	[CompilerGenerated]
	public List<DataModelItem> get_ChestReward() { }

	public List<DataModelItem> get_ChestRewardProto() { }

	[CompilerGenerated]
	public List<DataModelItem> get_GoldReward() { }

	public List<DataModelItem> get_GoldRewardProto() { }

	[CompilerGenerated]
	private void set_CheckPointReward(List<DataModelItem> value) { }

	public void set_CheckPointRewardProto(List<DataModelItem> value) { }

	[CompilerGenerated]
	private void set_ChestFinalReward(List<DataModelItem> value) { }

	public void set_ChestFinalRewardProto(List<DataModelItem> value) { }

	[CompilerGenerated]
	private void set_ChestReward(List<DataModelItem> value) { }

	public void set_ChestRewardProto(List<DataModelItem> value) { }

	[CompilerGenerated]
	private void set_GoldReward(List<DataModelItem> value) { }

	public void set_GoldRewardProto(List<DataModelItem> value) { }

}

