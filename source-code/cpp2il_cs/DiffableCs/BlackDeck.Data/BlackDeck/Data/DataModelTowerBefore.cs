namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
[ProtoContract]
public sealed class DataModelTowerBefore : DataModelBase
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
	[CompilerGenerated]
	private Dictionary<Int32, DataModelTowerLoot> <Loot>k__BackingField; //Field offset: 0x70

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

	public DataModelTowerBefore() { }

	public int get_CheckpointRewardTakenProto() { }

	public bool get_IsActiveProto() { }

	public int get_LastProgressProto() { }

	[CompilerGenerated]
	public Dictionary<Int32, DataModelTowerLoot> get_Loot() { }

	public Dictionary<Int32, DataModelTowerLoot> get_LootProto() { }

	public int get_MaxFloorProto() { }

	public int get_MaxProgressProto() { }

	public void set_CheckpointRewardTakenProto(int value) { }

	public void set_IsActiveProto(bool value) { }

	public void set_LastProgressProto(int value) { }

	[CompilerGenerated]
	public void set_Loot(Dictionary<Int32, DataModelTowerLoot> value) { }

	public void set_LootProto(Dictionary<Int32, DataModelTowerLoot> value) { }

	public void set_MaxFloorProto(int value) { }

	public void set_MaxProgressProto(int value) { }

}

