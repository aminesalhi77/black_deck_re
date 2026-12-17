using System;
using CodeStage.AntiCheat.ObscuredTypes;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public sealed class DataOffersStateWeight : DataModelBase, IDataOffersStateWeight
{
	[JsonIgnore]
	float IDataOffersStateWeight.Weight => 0f;

	[JsonIgnore]
	DateTime IDataOffersStateWeight.TriggerDate => default;

	[JsonProperty("w")]
	public ObscuredFloat weight { get; private set; }

	[JsonProperty("s")]
	public ObscuredLong triggerDate { get; private set; }

	[ProtoMember(1, Name = "weight")]
	[JsonIgnore]
	public float weightProto
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	[JsonIgnore]
	[ProtoMember(2, Name = "triggerDate")]
	public long triggerDateProto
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
	public DataOffersStateWeight()
	{
	}

	public DataOffersStateWeight(float weight, long triggerTicks)
	{
	}
}
