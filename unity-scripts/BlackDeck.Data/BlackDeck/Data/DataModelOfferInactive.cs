using System;
using System.Collections.Generic;
using CodeStage.AntiCheat.ObscuredTypes;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public sealed class DataModelOfferInactive : DataModelOfferBase, IDataOfferInactive, IDataOfferBase
{
	[JsonIgnore]
	int IDataOfferInactive.DaysInactive => 0;

	[JsonProperty("DaysInactive")]
	public ObscuredInt daysInactive { get; internal set; }

	[ProtoMember(1, Name = "daysInactive")]
	[JsonIgnore]
	public int daysInactiveProto
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[ProtoMember(2, Name = "id")]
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

	[JsonConstructor]
	public DataModelOfferInactive()
	{
	}

	public DataModelOfferInactive(string id, List<DataModelItem> item, int dayInactive)
	{
	}
}
