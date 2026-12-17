using System;
using System.Collections.Generic;
using CodeStage.AntiCheat.ObscuredTypes;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public sealed class DataModelFragmentSummonBefore : DataModelBase
{
	[JsonProperty("Shards")]
	public Dictionary<string, ObscuredInt> shards;

	[JsonProperty("Limit")]
	public Dictionary<string, ObscuredInt> limit;

	[ProtoMember(1, Name = "shards")]
	[JsonIgnore]
	public IDictionary<string, int> shardsProto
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
	[ProtoMember(2, Name = "limit")]
	public IDictionary<string, int> limitProto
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
