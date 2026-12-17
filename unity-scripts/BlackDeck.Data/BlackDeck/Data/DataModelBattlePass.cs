using System;
using CodeStage.AntiCheat.ObscuredTypes;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public class DataModelBattlePass : DataModelBase, IDataModelBattlePass
{
	[JsonProperty("id")]
	public string Id { get; internal set; }

	[JsonProperty("t")]
	public ObscuredLong AdWatchedTime { get; internal set; }

	[JsonProperty("a")]
	public bool IsTournamentAlert { get; internal set; }

	string IDataModelBattlePass.Id => null;

	long IDataModelBattlePass.AdWatchedTime => 0L;

	bool IDataModelBattlePass.IsTournamentAlert => false;

	[ProtoMember(1, Name = "Id")]
	[JsonIgnore]
	public string IdProto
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
	[ProtoMember(2, Name = "AdWatchedTime")]
	public long AdWatchedTimeProto
	{
		get
		{
			return 0L;
		}
		set
		{
		}
	}

	[ProtoMember(3, Name = "IsTournamentAlert")]
	[JsonIgnore]
	public bool IsTournamentAlertProto
	{
		get
		{
			return false;
		}
		set
		{
		}
	}
}
