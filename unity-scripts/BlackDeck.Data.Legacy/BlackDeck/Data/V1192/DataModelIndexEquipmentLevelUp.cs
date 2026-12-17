using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace BlackDeck.Data.V1192;

[Serializable]
public sealed class DataModelIndexEquipmentLevelUp
{
	[JsonProperty("i")]
	public List<DataModelIndexEquipmentLevelUpLevel> indexes { get; private set; }

	[JsonConstructor]
	public DataModelIndexEquipmentLevelUp()
	{
	}

	public DataModelIndexEquipmentLevelUp(List<DataModelIndexEquipmentLevelUpLevel> indexes)
	{
	}
}
