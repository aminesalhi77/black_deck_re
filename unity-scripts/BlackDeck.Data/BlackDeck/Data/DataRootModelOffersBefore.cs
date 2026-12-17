using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public sealed class DataRootModelOffersBefore : DataRootModelBase
{
	[JsonProperty("Segments")]
	public List<string> Segments { get; internal set; }

	[JsonProperty("OffersState")]
	public DataModelOffersStateBefore OffersState { get; internal set; }

	[JsonProperty("MultiSelectAttackTypeIndex")]
	public int MultiSelectAttackTypeIndex { get; internal set; }

	[JsonProperty("MultiSelectFactionIndex")]
	public int MultiSelectFactionIndex { get; internal set; }

	[ProtoMember(1, Name = "Segments")]
	[JsonIgnore]
	public List<string> SegmentsProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ProtoMember(2, Name = "OffersState")]
	[JsonIgnore]
	public DataModelOffersStateBefore OffersStateProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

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

	[ProtoMember(4, Name = "MultiSelectFactionIndex")]
	[JsonIgnore]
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
}
