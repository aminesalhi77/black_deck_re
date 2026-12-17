using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace BlackDeck.Data.V1192;

[Serializable]
public sealed class DataModelIndexEquipmentLevelUpLevel
{
	[JsonProperty("v")]
	public List<int> values;
}
