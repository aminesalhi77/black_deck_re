using System;
using CodeStage.AntiCheat.ObscuredTypes;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public class DataModelGuildWarDailyReward : DataModelBase, IDataModelGuildWarDailyReward
{
	[JsonProperty("wi")]
	internal ObscuredString warId;

	[JsonProperty("ic")]
	internal ObscuredBool isClaimed;

	[JsonProperty("gi")]
	internal ObscuredString guildId;

	[JsonProperty("stt")]
	internal ObscuredLong startTimeTicks;

	[JsonIgnore]
	string IDataModelGuildWarDailyReward.WarId => null;

	[JsonIgnore]
	bool IDataModelGuildWarDailyReward.IsClaimed => false;

	[JsonIgnore]
	string IDataModelGuildWarDailyReward.GuildId => null;

	[JsonIgnore]
	long IDataModelGuildWarDailyReward.StartTimeTicks => 0L;

	[ProtoMember(1, Name = "warId")]
	[JsonIgnore]
	public string warIdProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ProtoMember(2, Name = "isClaimed")]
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

	[ProtoMember(3, Name = "guildId")]
	[JsonIgnore]
	public string guildIdProto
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
	[ProtoMember(4, Name = "startTimeTicks")]
	public long startTimeTicksProto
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
	public DataModelGuildWarDailyReward()
	{
	}

	internal DataModelGuildWarDailyReward(string warId, string guildId, long startTimeTicks)
	{
	}
}
