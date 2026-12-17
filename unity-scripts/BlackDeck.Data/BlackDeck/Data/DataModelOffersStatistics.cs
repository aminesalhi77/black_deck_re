using System;
using CodeStage.AntiCheat.ObscuredTypes;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public sealed class DataModelOffersStatistics : DataModelBase
{
	[JsonProperty("time")]
	public ObscuredLong time { get; private set; }

	[JsonProperty("value")]
	public ObscuredInt value { get; private set; }

	[ProtoMember(1, Name = "time")]
	[JsonIgnore]
	public long timeProto
	{
		get
		{
			return 0L;
		}
		set
		{
		}
	}

	[ProtoMember(2, Name = "value")]
	[JsonIgnore]
	public int valueProto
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
	public DataModelOffersStatistics()
	{
	}

	public DataModelOffersStatistics(long rawTicks, int value)
	{
	}
}
