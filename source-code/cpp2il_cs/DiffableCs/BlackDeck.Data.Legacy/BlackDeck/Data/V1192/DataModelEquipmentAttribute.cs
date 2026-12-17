namespace BlackDeck.Data.V1192;

public class DataModelEquipmentAttribute
{
	[JsonIgnore]
	internal EquipmentAttributeType Type; //Field offset: 0x10
	[JsonIgnore]
	internal float Value; //Field offset: 0x14
	[JsonIgnore]
	internal int Level; //Field offset: 0x18

	public DataModelEquipmentAttribute(EquipmentAttributeType type, int level, float value) { }

}

