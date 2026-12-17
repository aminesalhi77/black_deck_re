using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace BlackDeck.Data.V1192;

[Serializable]
public sealed class DataRootModelMissions
{
	[JsonProperty("Missions")]
	public List<DataModelMission> Missions { get; set; }

	[JsonProperty("Tiers")]
	public Dictionary<DataTypes.MissionType, int> Tiers { get; set; }

	[JsonConstructor]
	public DataRootModelMissions()
	{
	}
}
