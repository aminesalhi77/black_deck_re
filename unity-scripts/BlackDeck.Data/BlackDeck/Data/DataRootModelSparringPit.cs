using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public sealed class DataRootModelSparringPit : DataRootModelBase
{
	[JsonProperty("Slots")]
	public List<DataModelSparringPitSlot> Slots;

	[ProtoMember(1, Name = "Slots")]
	[JsonIgnore]
	public List<DataModelSparringPitSlot> SlotsProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}
}
