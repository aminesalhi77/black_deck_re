using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public class DataRootModelLiveOps : DataRootModelBase, IDataRootModelLiveOps
{
	[ProtoMember(1, Name = "LiveOps")]
	[JsonIgnore]
	public Dictionary<string, DataModelLiveOps> LiveOpsProto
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
	[ProtoMember(2, Name = "TempleRaiding")]
	public DataModelTempleRaiding TempleRaidingProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ProtoMember(3, Name = "BotsState")]
	[JsonIgnore]
	public Dictionary<string, DataModelBotsState> BotsStateProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ProtoMember(4, Name = "BattlePass")]
	[JsonIgnore]
	public DataModelBattlePass BattlePassProto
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
	[ProtoMember(5, Name = "SeasonShownNewWeekPopUps")]
	public Dictionary<string, int> SeasonShownNewWeekPopUpsProto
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
	IReadOnlyDictionary<string, IDataModelLiveOps> IDataRootModelLiveOps.LiveOps => null;

	[JsonIgnore]
	IDataModelTempleRaiding IDataRootModelLiveOps.TempleRaiding => null;

	[JsonIgnore]
	IDataModelBattlePass IDataRootModelLiveOps.BattlePass => null;

	[JsonIgnore]
	IReadOnlyDictionary<string, int> IDataRootModelLiveOps.SeasonShownNewWeekPopUps => null;

	[JsonProperty("LiveOps")]
	public Dictionary<string, DataModelLiveOps> LiveOps { get; internal set; }

	[JsonProperty("TempleRaiding")]
	public DataModelTempleRaiding TempleRaiding { get; internal set; }

	[JsonProperty("BattlePass")]
	public DataModelBattlePass BattlePass { get; internal set; }

	[JsonProperty("BotsState")]
	public Dictionary<string, DataModelBotsState> BotsState { get; internal set; }

	[JsonProperty("SeasonShownNewWeekPopUps")]
	public Dictionary<string, int> SeasonShownNewWeekPopUps { get; internal set; }

	[JsonConstructor]
	public DataRootModelLiveOps()
	{
	}
}
