using System;
using System.Collections.Generic;
using CodeStage.AntiCheat.ObscuredTypes;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public sealed class DataModelFuseElement : DataModelBase
{
	private Dictionary<string, string> _slots;

	[JsonProperty("SlotsState")]
	internal Dictionary<int, ObscuredString> SlotsState;

	[ProtoMember(1, Name = "Slots")]
	[JsonIgnore]
	[Obsolete("[BDM-19730] Since v1.31.1 used property SlotsStateProto")]
	public IDictionary<string, string> SlotsProtoObsolete
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ProtoMember(2, Name = "SlotsState")]
	[JsonIgnore]
	public IDictionary<int, string> SlotsStateProto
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
