using System;
using System.Collections.Generic;
using CodeStage.AntiCheat.ObscuredTypes;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public sealed class DataRootModelResources : DataRootModelBase
{
	[JsonProperty("Resources")]
	public Dictionary<ConfigEnums.ResourceType, ObscuredInt> Resources;

	[ProtoMember(1, Name = "Resources")]
	[JsonIgnore]
	public IDictionary<int, int> ResourcesProto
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
