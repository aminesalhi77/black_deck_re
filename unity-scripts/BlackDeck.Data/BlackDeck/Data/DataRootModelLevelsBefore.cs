using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public class DataRootModelLevelsBefore : DataRootModelBase
{
	[JsonProperty("CampaignLevels")]
	public List<DataModelProgressCampaign> CampaignLevels;

	[JsonProperty("DungeonsMode")]
	public Dictionary<string, DataModelProgressDungeon> DungeonModeProgress;

	[ProtoMember(1, Name = "CampaignLevels")]
	[JsonIgnore]
	public List<DataModelProgressCampaign> CampaignLevelsProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ProtoMember(2, Name = "DungeonModeProgress")]
	[JsonIgnore]
	public Dictionary<string, DataModelProgressDungeon> DungeonModeProgressProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}
}
