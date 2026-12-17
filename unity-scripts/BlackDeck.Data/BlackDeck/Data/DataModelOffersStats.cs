using System;
using CodeStage.AntiCheat.ObscuredTypes;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public sealed class DataModelOffersStats : DataModelBase, IDataOffersStateStats
{
	[JsonProperty("missed")]
	public ObscuredInt missed { get; private set; }

	[JsonProperty("bought")]
	public ObscuredInt bought { get; private set; }

	[JsonIgnore]
	int IDataOffersStateStats.Missed => 0;

	[JsonIgnore]
	int IDataOffersStateStats.Bought => 0;

	[JsonIgnore]
	[ProtoMember(1, Name = "missed")]
	public int missedProto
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
	[ProtoMember(2, Name = "bought")]
	public int boughtProto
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
	public DataModelOffersStats()
	{
	}

	public DataModelOffersStats(int bought, int missed)
	{
	}
}
