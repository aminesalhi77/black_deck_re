using System;
using CodeStage.AntiCheat.ObscuredTypes;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public sealed class DataModelOffersCooldown : DataModelBase, IDataOffersStateCooldown
{
	[JsonProperty("unlocks")]
	public ObscuredLong unlocks { get; internal set; }

	[JsonIgnore]
	DateTime IDataOffersStateCooldown.Unlocks => default;

	[ProtoMember(1, Name = "unlocks")]
	[JsonIgnore]
	public long unlocksProto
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
	public DataModelOffersCooldown()
	{
	}

	public DataModelOffersCooldown(long rawTicks)
	{
	}
}
