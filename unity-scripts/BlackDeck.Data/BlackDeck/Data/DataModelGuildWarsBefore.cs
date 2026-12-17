using System;
using System.Collections.Generic;
using CodeStage.AntiCheat.ObscuredTypes;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public class DataModelGuildWarsBefore : DataModelBase
{
	[JsonProperty("cw")]
	internal ObscuredString currentWarId;

	[JsonProperty("uc")]
	internal List<ObscuredString> usedCards;

	[JsonProperty("dr")]
	internal List<DataModelGuildWarDailyReward> dailyRewards;

	[JsonProperty("jd")]
	internal ObscuredLong joinDateTicks;

	[JsonProperty("sr")]
	internal List<DataModelGuildWarSeasonReward> seasonRewards;

	[JsonProperty("inwa")]
	internal ObscuredBool isNewWarAlert;

	[JsonProperty("wert")]
	internal ObscuredLong warEnergyRefreshTimeTicks;

	[ProtoMember(1, Name = "currentWarId")]
	[JsonIgnore]
	public string currentWarIdProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ProtoMember(2, Name = "usedCards")]
	[JsonIgnore]
	public IList<string> usedCardsProto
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
	[ProtoMember(3, Name = "dailyRewards")]
	public List<DataModelGuildWarDailyReward> dailyRewardsProto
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
	[ProtoMember(4, Name = "joinDateTicks")]
	public long joinDateTicksProto
	{
		get
		{
			return 0L;
		}
		set
		{
		}
	}

	[JsonIgnore]
	[ProtoMember(5, Name = "seasonRewards")]
	public List<DataModelGuildWarSeasonReward> seasonRewardsProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ProtoMember(6, Name = "isNewWarAlert")]
	[JsonIgnore]
	public bool isNewWarAlertProto
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[JsonIgnore]
	[ProtoMember(7, Name = "warEnergyRefreshTimeTicks")]
	public long warEnergyRefreshTimeTicksProto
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
	public DataModelGuildWarsBefore()
	{
	}
}
