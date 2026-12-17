using System;
using System.Collections.Generic;
using CodeStage.AntiCheat.ObscuredTypes;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public class DataRootModelGuildWars : DataRootModelBase, IDataModelGuildWars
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

	[JsonIgnore]
	[ProtoMember(2, Name = "usedCards")]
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

	[ProtoMember(4, Name = "joinDateTicks")]
	[JsonIgnore]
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

	[ProtoMember(5, Name = "seasonRewards")]
	[JsonIgnore]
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

	[JsonIgnore]
	string IDataModelGuildWars.CurrentWarId => null;

	[JsonIgnore]
	IReadOnlyList<string> IDataModelGuildWars.UsedCards => null;

	[JsonIgnore]
	IReadOnlyList<IDataModelGuildWarDailyReward> IDataModelGuildWars.DailyReward => null;

	[JsonIgnore]
	long IDataModelGuildWars.JoinDateTicks => 0L;

	[JsonIgnore]
	IReadOnlyList<IDataModelGuildWarSeasonReward> IDataModelGuildWars.SeasonRewards => null;

	[JsonIgnore]
	bool IDataModelGuildWars.IsNewWarAlert => false;

	[JsonIgnore]
	long IDataModelGuildWars.WarEnergyRefreshTimeTicks => 0L;

	[JsonConstructor]
	public DataRootModelGuildWars()
	{
	}
}
