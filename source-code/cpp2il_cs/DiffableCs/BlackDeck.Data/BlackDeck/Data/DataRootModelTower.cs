namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
[ProtoContract]
public sealed class DataRootModelTower : DataRootModelBase, IDataModelTower
{
	[JsonProperty("a")]
	public ObscuredBool IsActive; //Field offset: 0x10
	[JsonProperty("mp")]
	public ObscuredInt MaxProgress; //Field offset: 0x1C
	[JsonProperty("lp")]
	public ObscuredInt LastProgress; //Field offset: 0x30
	[JsonProperty("mf")]
	public ObscuredInt MaxFloor; //Field offset: 0x44
	[JsonProperty("rt")]
	public ObscuredInt CheckpointRewardTaken; //Field offset: 0x58
	[JsonProperty("psi")]
	public Dictionary<String, ObscuredInt> PricesShiftIndex; //Field offset: 0x70
	[JsonProperty("WasShownOpenPopup")]
	public bool WasShownOpenPopup; //Field offset: 0x78
	[CompilerGenerated]
	private Dictionary<Int32, DataModelTowerLoot> <Loot>k__BackingField; //Field offset: 0x80

	[JsonIgnore]
	private override bool BlackDeck.IDataModelTower.IsActive
	{
		private get { } //Length: 20
	}

	[JsonIgnore]
	private override int BlackDeck.IDataModelTower.LastProgress
	{
		private get { } //Length: 48
	}

	[JsonIgnore]
	private override int BlackDeck.IDataModelTower.MaxFloor
	{
		private get { } //Length: 48
	}

	[JsonIgnore]
	private override int BlackDeck.IDataModelTower.MaxProgress
	{
		private get { } //Length: 48
	}

	[JsonIgnore]
	private override IReadOnlyDictionary<String, Int32> BlackDeck.IDataModelTower.PricesShiftIndex
	{
		private get { } //Length: 72
	}

	[JsonIgnore]
	private override bool BlackDeck.IDataModelTower.WasShownOpenPopup
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(5, Name = "CheckpointRewardTaken")]
	public int CheckpointRewardTakenProto
	{
		 get { } //Length: 48
		 set { } //Length: 64
	}

	[JsonIgnore]
	[ProtoMember(1, Name = "IsActive")]
	public bool IsActiveProto
	{
		 get { } //Length: 20
		 set { } //Length: 36
	}

	[JsonIgnore]
	[ProtoMember(3, Name = "LastProgress")]
	public int LastProgressProto
	{
		 get { } //Length: 48
		 set { } //Length: 64
	}

	[JsonProperty("lt")]
	public Dictionary<Int32, DataModelTowerLoot> Loot
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(6, Name = "Loot")]
	public Dictionary<Int32, DataModelTowerLoot> LootProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(4, Name = "MaxFloor")]
	public int MaxFloorProto
	{
		 get { } //Length: 48
		 set { } //Length: 64
	}

	[JsonIgnore]
	[ProtoMember(2, Name = "MaxProgress")]
	public int MaxProgressProto
	{
		 get { } //Length: 48
		 set { } //Length: 64
	}

	[JsonIgnore]
	[ProtoMember(7, Name = "PricesShiftIndex")]
	public IDictionary<String, Int32> PricesShiftIndexProto
	{
		 get { } //Length: 72
		 set { } //Length: 180
	}

	[JsonIgnore]
	[ProtoMember(8, Name = "WasShownOpenPopup")]
	public bool WasShownOpenPopupProto
	{
		 get { } //Length: 8
		 set { } //Length: 12
	}

	public DataRootModelTower() { }

	private override bool BlackDeck.IDataModelTower.get_IsActive() { }

	private override int BlackDeck.IDataModelTower.get_LastProgress() { }

	private override int BlackDeck.IDataModelTower.get_MaxFloor() { }

	private override int BlackDeck.IDataModelTower.get_MaxProgress() { }

	private override IReadOnlyDictionary<String, Int32> BlackDeck.IDataModelTower.get_PricesShiftIndex() { }

	private override bool BlackDeck.IDataModelTower.get_WasShownOpenPopup() { }

	public int get_CheckpointRewardTakenProto() { }

	public bool get_IsActiveProto() { }

	public int get_LastProgressProto() { }

	[CompilerGenerated]
	public Dictionary<Int32, DataModelTowerLoot> get_Loot() { }

	public Dictionary<Int32, DataModelTowerLoot> get_LootProto() { }

	public int get_MaxFloorProto() { }

	public int get_MaxProgressProto() { }

	public IDictionary<String, Int32> get_PricesShiftIndexProto() { }

	public bool get_WasShownOpenPopupProto() { }

	public void ResetTower() { }

	public void set_CheckpointRewardTakenProto(int value) { }

	public void set_IsActiveProto(bool value) { }

	public void set_LastProgressProto(int value) { }

	[CompilerGenerated]
	public void set_Loot(Dictionary<Int32, DataModelTowerLoot> value) { }

	public void set_LootProto(Dictionary<Int32, DataModelTowerLoot> value) { }

	public void set_MaxFloorProto(int value) { }

	public void set_MaxProgressProto(int value) { }

	public void set_PricesShiftIndexProto(IDictionary<String, Int32> value) { }

	public void set_WasShownOpenPopupProto(bool value) { }

	public bool UpdateTowerEvents() { }

}

