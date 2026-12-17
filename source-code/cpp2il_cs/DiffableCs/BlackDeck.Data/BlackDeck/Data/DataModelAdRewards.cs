namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
[ProtoContract]
public class DataModelAdRewards : DataModelBase, IDataModelAdRewards
{
	[JsonProperty("rc")]
	public Dictionary<String, Int32> rewardCategories; //Field offset: 0x10
	[CompilerGenerated]
	private Dictionary<String, DataModelAdRewardsPlaceCategory> <PlaceCategories>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private ObscuredInt <Counter>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private ObscuredInt <TowerCounter>k__BackingField; //Field offset: 0x34

	private override int BlackDeck.IDataModelAdRewards.Counter
	{
		private get { } //Length: 48
	}

	private override IReadOnlyDictionary<String, IDataModelAdRewardsPlaceCategory> BlackDeck.IDataModelAdRewards.Places
	{
		private get { } //Length: 72
	}

	private override int BlackDeck.IDataModelAdRewards.TowerCounter
	{
		private get { } //Length: 48
	}

	[JsonProperty("c")]
	public internal ObscuredInt Counter
	{
		[CompilerGenerated]
		 get { } //Length: 20
		[CompilerGenerated]
		internal set { } //Length: 20
	}

	[JsonIgnore]
	[ProtoMember(3, Name = "Counter")]
	public int CounterProto
	{
		 get { } //Length: 48
		 set { } //Length: 64
	}

	[JsonProperty("p")]
	public internal Dictionary<String, DataModelAdRewardsPlaceCategory> PlaceCategories
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(2, Name = "PlaceCategories")]
	public IDictionary<String, DataModelAdRewardsPlaceCategory> PlaceCategoriesProto
	{
		 get { } //Length: 8
		 set { } //Length: 132
	}

	public override IReadOnlyDictionary<String, Int32> RewardCategories
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(1, Name = "rewardCategories")]
	public IDictionary<String, Int32> RewardCategoriesProto
	{
		 get { } //Length: 8
		 set { } //Length: 132
	}

	[JsonProperty("tc")]
	public internal ObscuredInt TowerCounter
	{
		[CompilerGenerated]
		 get { } //Length: 20
		[CompilerGenerated]
		internal set { } //Length: 20
	}

	[JsonIgnore]
	[ProtoMember(4, Name = "TowerCounter")]
	public int TowerCounterProto
	{
		 get { } //Length: 48
		 set { } //Length: 64
	}

	[JsonConstructor]
	public DataModelAdRewards() { }

	private override int BlackDeck.IDataModelAdRewards.get_Counter() { }

	private override IReadOnlyDictionary<String, IDataModelAdRewardsPlaceCategory> BlackDeck.IDataModelAdRewards.get_Places() { }

	private override int BlackDeck.IDataModelAdRewards.get_TowerCounter() { }

	public void CooldownTowerCounter() { }

	[CompilerGenerated]
	public ObscuredInt get_Counter() { }

	public int get_CounterProto() { }

	[CompilerGenerated]
	public Dictionary<String, DataModelAdRewardsPlaceCategory> get_PlaceCategories() { }

	public IDictionary<String, DataModelAdRewardsPlaceCategory> get_PlaceCategoriesProto() { }

	public override IReadOnlyDictionary<String, Int32> get_RewardCategories() { }

	public IDictionary<String, Int32> get_RewardCategoriesProto() { }

	[CompilerGenerated]
	public ObscuredInt get_TowerCounter() { }

	public int get_TowerCounterProto() { }

	public void ResetConsecutive() { }

	public void ResetDay() { }

	public void ResetTowerCounter() { }

	[CompilerGenerated]
	internal void set_Counter(ObscuredInt value) { }

	public void set_CounterProto(int value) { }

	[CompilerGenerated]
	internal void set_PlaceCategories(Dictionary<String, DataModelAdRewardsPlaceCategory> value) { }

	public void set_PlaceCategoriesProto(IDictionary<String, DataModelAdRewardsPlaceCategory> value) { }

	public void set_RewardCategoriesProto(IDictionary<String, Int32> value) { }

	[CompilerGenerated]
	internal void set_TowerCounter(ObscuredInt value) { }

	public void set_TowerCounterProto(int value) { }

}

