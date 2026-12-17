using System;
using System.Collections.Generic;
using CodeStage.AntiCheat.ObscuredTypes;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public sealed class DataModelTimersBefore : DataModelBase
{
	[JsonProperty("Timers")]
	public Dictionary<TimersType, ObscuredLong> Timers;

	[JsonProperty("Resources")]
	public Dictionary<ConfigEnums.ResourceType, ObscuredLong> Resources;

	[JsonProperty("TemporaryResources")]
	public Dictionary<ConfigEnums.ResourceType, ObscuredLong> TemporaryResources;

	[ProtoMember(1, Name = "Timers")]
	[JsonIgnore]
	public IDictionary<int, long> TimersProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[JsonIgnore]
	[ProtoMember(2, Name = "Resources")]
	public IDictionary<int, long> ResourcesProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[JsonIgnore]
	[ProtoMember(3, Name = "TemporaryResources")]
	public IDictionary<int, long> TemporaryResourcesProto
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
