using System;
using System.Collections.Generic;
using CodeStage.AntiCheat.ObscuredTypes;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public sealed class DataModelRewardsDaily : DataModelBase, IDataModelRewardDaily
{
	[JsonProperty("d")]
	public ObscuredInt Day { get; private set; }

	[JsonProperty("r")]
	public List<DataModelItem> Rewards { get; private set; }

	[JsonIgnore]
	IReadOnlyList<IDataModelItem> IDataModelRewardDaily.Rewards => null;

	[JsonIgnore]
	int IDataModelRewardDaily.Day => 0;

	[JsonIgnore]
	[ProtoMember(1, Name = "Day")]
	public int DayProto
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
	[ProtoMember(2, Name = "Rewards")]
	public List<DataModelItem> RewardsProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public DataModelRewardsDaily()
	{
	}

	public DataModelRewardsDaily(int day, IEnumerable<DataModelItem> rewards)
	{
	}
}
