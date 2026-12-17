using System;
using System.Collections.Generic;
using CodeStage.AntiCheat.ObscuredTypes;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public sealed class DataRootModelFragmentSummon : DataRootModelBase, IDataModelFragmentSummon
{
	[JsonProperty("Shards")]
	public Dictionary<string, ObscuredInt> shards;

	[JsonProperty("Limit")]
	public Dictionary<string, ObscuredInt> limit;

	[JsonIgnore]
	[ProtoMember(1, Name = "shards")]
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

	[ProtoMember(2, Name = "limit")]
	[JsonIgnore]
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

	[JsonIgnore]
	IReadOnlyDictionary<string, int> IDataModelFragmentSummon.Shards => null;

	[JsonIgnore]
	IReadOnlyDictionary<string, int> IDataModelFragmentSummon.Limit => null;
}
