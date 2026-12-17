namespace BlackDeck.Data.V1192;

[Nullable(0)]
[NullableContext(1)]
public sealed class DataRootModelEquipments
{
	[JsonProperty("Equipments")]
	public List<DataModelEquipment> Equipments; //Field offset: 0x10
	[JsonProperty("EquipmentsLevelUpIndexes")]
	public DataModelIndexEquipmentLevelUp EquipmentsLevelUpIndexes; //Field offset: 0x18

	public DataRootModelEquipments() { }

}

