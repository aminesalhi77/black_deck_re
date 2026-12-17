using System;
using CodeStage.AntiCheat.ObscuredTypes;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public sealed class DataModelSparringPitSlot : DataModelBase, IDataModelSparringPitSlot
{
	[JsonIgnore]
	DateTime IDataModelSparringPitSlot.Timer => default;

	[JsonIgnore]
	string IDataModelSparringPitSlot.CardId => null;

	[JsonIgnore]
	int IDataModelSparringPitSlot.Level => 0;

	[JsonIgnore]
	int IDataModelSparringPitSlot.TimeToLevelUp => 0;

	[JsonProperty("cardId")]
	public string cardId { get; set; }

	[JsonProperty("level")]
	public ObscuredInt level { get; set; }

	[JsonProperty("timer")]
	public ObscuredLong timer { get; set; }

	[JsonProperty("timeToLevelUp")]
	public ObscuredInt timeToLevelUp { get; set; }

	[JsonIgnore]
	[ProtoMember(1, Name = "cardId")]
	public string cardIdProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ProtoMember(2, Name = "level")]
	[JsonIgnore]
	public int levelProto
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
	[ProtoMember(3, Name = "timer")]
	public long timerProto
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
	[ProtoMember(4, Name = "timeToLevelUp")]
	public int timeToLevelUpProto
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[JsonConstructor]
	public DataModelSparringPitSlot()
	{
	}
}
