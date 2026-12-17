using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace BlackDeck.Data.V1192;

[Serializable]
public class DataModelEquipment
{
	[JsonProperty("i")]
	public string SetId;

	[JsonProperty("s")]
	public EquipmentSlot Slot;

	[JsonProperty("r")]
	public EquipmentRarity Rarity;

	[JsonProperty("ra")]
	public int Rank;

	[JsonProperty("l")]
	public int Level;

	[JsonProperty("o")]
	public bool IsOld;

	[JsonProperty("a")]
	public string IdAttributeConfig;

	[JsonProperty("t")]
	public List<EquipmentAttributeType> AttributeTypes;

	[JsonConstructor]
	public DataModelEquipment()
	{
	}

	public DataModelEquipment(string setId, EquipmentSlot slot, EquipmentRarity rarity, int rank, int level, List<(EquipmentAttributeType type, int level, float value)> attributes, string idAttributeConfig)
	{
	}

	public DataModelEquipment(string setId, EquipmentSlot slot, EquipmentRarity rarity, int rank, int level, List<EquipmentAttributeType> attributeTypes, bool isOld, string idAttributeConfig)
	{
	}
}
