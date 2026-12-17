using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace BlackDeck.Data.V1192;

[Serializable]
public sealed class DataRootModelEquipments
{
	[JsonProperty("Equipments")]
	public List<DataModelEquipment> Equipments;

	[JsonProperty("EquipmentsLevelUpIndexes")]
	public DataModelIndexEquipmentLevelUp EquipmentsLevelUpIndexes;
}
