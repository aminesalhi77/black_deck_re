namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
[ProtoContract]
public sealed class DataRootModelEquipments : DataRootModelBase
{
	[JsonProperty("Equipments")]
	public List<DataModelEquipment> Equipments; //Field offset: 0x10
	[JsonProperty("EquipmentsLevelUpIndexes")]
	internal DataModelIndexEquipmentLevelUp EquipmentsLevelUpIndexes; //Field offset: 0x18

	[JsonIgnore]
	[ProtoMember(2, Name = "EquipmentsLevelUpIndexes")]
	public DataModelIndexEquipmentLevelUp EquipmentsLevelUpIndexesProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(1, Name = "Equipments")]
	public List<DataModelEquipment> EquipmentsProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public DataRootModelEquipments() { }

	public DataModelIndexEquipmentLevelUp get_EquipmentsLevelUpIndexesProto() { }

	public List<DataModelEquipment> get_EquipmentsProto() { }

	public void set_EquipmentsLevelUpIndexesProto(DataModelIndexEquipmentLevelUp value) { }

	public void set_EquipmentsProto(List<DataModelEquipment> value) { }

}

