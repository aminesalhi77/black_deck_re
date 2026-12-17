using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace BlackDeck.Data.V1192;

[Serializable]
public sealed class DataRootModelLevels
{
	[JsonProperty("CampaignLevels")]
	public List<DataModelProgressCampaign> CampaignLevels;

	[JsonProperty("DungeonsMode")]
	public Dictionary<string, DataModelProgressDungeon> DungeonModeProgress;
}
