using System;
using CodeStage.AntiCheat.ObscuredTypes;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public sealed class DataModelOfferTrigger : DataModelBase, IDataOffersStateTriggers
{
	[JsonIgnore]
	string? IDataOffersStateTriggers.Id => null;

	[JsonIgnore]
	DateTime IDataOffersStateTriggers.Trigger => default;

	[JsonProperty("Id")]
	public string? id { get; private set; }

	[JsonProperty("trigger")]
	public ObscuredLong trigger { get; private set; }

	[ProtoMember(1, Name = "id")]
	[JsonIgnore]
	public string idProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ProtoMember(2, Name = "trigger")]
	[JsonIgnore]
	public long triggerProto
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
	public DataModelOfferTrigger()
	{
	}

	public DataModelOfferTrigger(string id, long ticks)
	{
	}
}
