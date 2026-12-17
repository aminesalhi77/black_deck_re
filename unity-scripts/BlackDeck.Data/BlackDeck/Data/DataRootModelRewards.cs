using System;
using System.Collections.Generic;
using CodeStage.AntiCheat.ObscuredTypes;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public sealed class DataRootModelRewards : DataRootModelBase
{
	[JsonProperty("CurrentDailyRewardDay")]
	public ObscuredInt CurrentDailyRewardDay;

	[ProtoMember(1, Name = "DailyRewards")]
	[JsonIgnore]
	public List<DataModelRewardsDaily> DailyRewardsProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ProtoMember(2, Name = "AdRewards")]
	[JsonIgnore]
	public DataModelAdRewards AdRewardsProto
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
	[ProtoMember(3, Name = "CurrentDailyRewardDay")]
	public int CurrentDailyRewardDayProto
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[JsonProperty("DailyRewards")]
	public List<DataModelRewardsDaily> DailyRewards { get; private set; }

	[JsonProperty("AdRewards")]
	public DataModelAdRewards AdRewards { get; private set; }

	[JsonConstructor]
	public DataRootModelRewards()
	{
	}

	public DataRootModelRewards(IEnumerable<DataModelRewardsDaily> generateDailyRewards)
	{
	}

	internal void Update(IReadOnlyList<DataModelRewardsDaily> rewardsDailies)
	{
	}
}
