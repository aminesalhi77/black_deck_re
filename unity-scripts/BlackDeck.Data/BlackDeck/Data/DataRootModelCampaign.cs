using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public sealed class DataRootModelCampaign : DataRootModelBase, IDataModelCampaign
{
	[JsonProperty("Progress")]
	public List<DataModelProgressCampaign> Progress;

	[JsonProperty("LastCampaignEpisodeEntered")]
	public int LastCampaignEpisodeEntered;

	[JsonProperty("LastCampaignLevelEntered")]
	public int LastCampaignLevelEntered;

	[ProtoMember(1, Name = "Progress")]
	[JsonIgnore]
	public List<DataModelProgressCampaign> ProgressProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[JsonIgnore]
	[ProtoMember(2, Name = "LastCampaignEpisodeEntered")]
	public int LastCampaignEpisodeEnteredProto
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[ProtoMember(3, Name = "LastCampaignLevelEntered")]
	[JsonIgnore]
	public int LastCampaignLevelEnteredProto
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[JsonIgnore]
	IReadOnlyList<IDataModelProgressCampaign> IDataModelCampaign.Progress => null;

	[JsonIgnore]
	int IDataModelCampaign.LastCampaignEpisodeEntered => 0;

	[JsonIgnore]
	int IDataModelCampaign.LastCampaignLevelEntered => 0;
}
