using System;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public sealed class DataRootModelOffers : DataRootModelBase, IDataModelOffers
{
	[ProtoMember(3, Name = "MultiSelectAttackTypeIndex")]
	[JsonIgnore]
	public int MultiSelectAttackTypeIndexProto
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
	[ProtoMember(4, Name = "MultiSelectFactionIndex")]
	public int MultiSelectFactionIndexProto
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[ProtoMember(5, Name = "ShowOffersCount")]
	[JsonIgnore]
	public int ShowOffersCountProto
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
	int IDataModelOffers.MultiSelectAttackTypeIndex => 0;

	[JsonIgnore]
	int IDataModelOffers.MultiSelectFactionIndex => 0;

	[JsonProperty("MultiSelectAttackTypeIndex")]
	public int MultiSelectAttackTypeIndex { get; internal set; }

	[JsonProperty("MultiSelectFactionIndex")]
	public int MultiSelectFactionIndex { get; internal set; }

	[JsonProperty("ShowOffersCount")]
	public int ShowOffersCount { get; internal set; }
}
