using CodeStage.AntiCheat.ObscuredTypes;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[ProtoContract]
public class DataModelAdRewardsPlaceCategory : DataModelBase, IDataModelAdRewardsPlaceCategory
{
	[JsonProperty("c")]
	public ObscuredInt DayCount { get; internal set; }

	[JsonProperty("c1")]
	public ObscuredInt ConsecutiveCount { get; internal set; }

	[JsonProperty("c2")]
	public ObscuredInt TotalCount { get; internal set; }

	[JsonProperty("t")]
	public ObscuredLong CooldownTime { get; internal set; }

	int IDataModelAdRewardsPlaceCategory.DayCount => 0;

	int IDataModelAdRewardsPlaceCategory.ConsecutiveCount => 0;

	int IDataModelAdRewardsPlaceCategory.TotalCount => 0;

	long IDataModelAdRewardsPlaceCategory.CooldownTime => 0L;

	[JsonIgnore]
	[ProtoMember(1, Name = "DayCount")]
	public int DayCountProto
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
	[ProtoMember(2, Name = "ConsecutiveCount")]
	public int ConsecutiveCountProto
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[ProtoMember(3, Name = "TotalCount")]
	[JsonIgnore]
	public int TotalCountProto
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
	[ProtoMember(4, Name = "CooldownTime")]
	public long CooldownTimeProto
	{
		get
		{
			return 0L;
		}
		set
		{
		}
	}

	[JsonConstructor]
	public DataModelAdRewardsPlaceCategory()
	{
	}
}
