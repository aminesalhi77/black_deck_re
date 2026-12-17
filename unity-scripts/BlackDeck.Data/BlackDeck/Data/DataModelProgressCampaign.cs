using System;
using System.Collections.Generic;
using CodeStage.AntiCheat.ObscuredTypes;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public sealed class DataModelProgressCampaign : DataModelBase, IDataModelProgressCampaign
{
	[JsonProperty("t")]
	public int Status { get; set; }

	[JsonProperty("s")]
	public int Starts { get; set; }

	[JsonProperty("w")]
	public List<ObscuredInt> Wins { get; set; }

	[JsonProperty("st")]
	public List<ObscuredInt> Stars { get; set; }

	[JsonIgnore]
	int IDataModelProgressCampaign.Status => 0;

	[JsonIgnore]
	int IDataModelProgressCampaign.Starts => 0;

	[JsonIgnore]
	[ProtoMember(1, Name = "Status")]
	public int StatusProto
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[ProtoMember(2, Name = "Starts")]
	[JsonIgnore]
	public int StartsProto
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
	[ProtoMember(3, Name = "Wins")]
	public IList<int> WinsProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ProtoMember(4, Name = "Stars")]
	[JsonIgnore]
	public IList<int> StarsProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public DataModelProgressCampaign()
	{
	}

	public DataModelProgressCampaign(int status, int starts)
	{
	}

	public void AddStart()
	{
	}

	public void SetCompleted(ConfigEnums.Difficult difficult)
	{
	}

	public void AddWins(int difficult, int count)
	{
	}

	public int GetWins(int difficult)
	{
		return 0;
	}

	public int GetStars(int difficult)
	{
		return 0;
	}

	public void SetStars(int difficult, int stars)
	{
	}
}
