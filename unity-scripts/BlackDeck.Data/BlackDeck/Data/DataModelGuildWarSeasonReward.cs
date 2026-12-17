using System;
using CodeStage.AntiCheat.ObscuredTypes;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public class DataModelGuildWarSeasonReward : DataModelBase, IDataModelGuildWarSeasonReward
{
	[JsonProperty("w")]
	internal ObscuredInt week;

	[JsonProperty("y")]
	internal ObscuredInt year;

	[JsonProperty("ic")]
	internal ObscuredBool isClaimed;

	[JsonIgnore]
	int IDataModelGuildWarSeasonReward.Week => 0;

	[JsonIgnore]
	int IDataModelGuildWarSeasonReward.Year => 0;

	[JsonIgnore]
	bool IDataModelGuildWarSeasonReward.IsClaimed => false;

	[ProtoMember(1, Name = "week")]
	[JsonIgnore]
	public int weekProto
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
	[ProtoMember(2, Name = "year")]
	public int yearProto
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[ProtoMember(3, Name = "isClaimed")]
	[JsonIgnore]
	public bool isClaimedProto
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[JsonConstructor]
	public DataModelGuildWarSeasonReward()
	{
	}

	internal DataModelGuildWarSeasonReward(int week, int year)
	{
	}
}
