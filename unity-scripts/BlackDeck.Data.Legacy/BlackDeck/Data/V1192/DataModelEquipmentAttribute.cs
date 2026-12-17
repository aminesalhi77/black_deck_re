using System;
using Newtonsoft.Json;

namespace BlackDeck.Data.V1192;

[Serializable]
public class DataModelEquipmentAttribute
{
	[JsonIgnore]
	internal EquipmentAttributeType Type;

	[JsonIgnore]
	internal float Value;

	[JsonIgnore]
	internal int Level;

	public DataModelEquipmentAttribute(EquipmentAttributeType type, int level, float value)
	{
	}
}
