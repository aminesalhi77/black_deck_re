namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
[ProtoContract]
public sealed class DataModelIndexEquipmentLevelUp : DataModelBase
{
	[CompilerGenerated]
	private List<DataModelIndexEquipmentLevelUpLevel> <indexes>k__BackingField; //Field offset: 0x10

	[JsonProperty("i")]
	public private List<DataModelIndexEquipmentLevelUpLevel> indexes
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(1, Name = "indexes")]
	public List<DataModelIndexEquipmentLevelUpLevel> indexesProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonConstructor]
	public DataModelIndexEquipmentLevelUp() { }

	public DataModelIndexEquipmentLevelUp(List<DataModelIndexEquipmentLevelUpLevel> indexes) { }

	public int Get(IDataModelEquipment equipment) { }

	[CompilerGenerated]
	public List<DataModelIndexEquipmentLevelUpLevel> get_indexes() { }

	public List<DataModelIndexEquipmentLevelUpLevel> get_indexesProto() { }

	public void Set(IDataModelEquipment equipment, int value) { }

	[CompilerGenerated]
	private void set_indexes(List<DataModelIndexEquipmentLevelUpLevel> value) { }

	public void set_indexesProto(List<DataModelIndexEquipmentLevelUpLevel> value) { }

}

