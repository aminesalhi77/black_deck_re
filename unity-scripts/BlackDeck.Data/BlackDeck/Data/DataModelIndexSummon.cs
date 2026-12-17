using System;
using System.Collections.Generic;
using CodeStage.AntiCheat.ObscuredTypes;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public sealed class DataModelIndexSummon : DataModelBase
{
	[JsonProperty("SummonType")]
	internal string summonType;

	[JsonProperty("Indexes", ObjectCreationHandling = ObjectCreationHandling.Replace)]
	internal List<ObscuredInt> indexes;

	[ProtoMember(1, Name = "summonType")]
	[JsonIgnore]
	public string summonTypeProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ProtoMember(2, Name = "indexes", OverwriteList = true)]
	[JsonIgnore]
	public IList<int> indexesProto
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
	public DataModelIndexSummon()
	{
	}

	internal DataModelIndexSummon(string newSummonType, ObscuredInt[] newIndexes)
	{
	}

	internal void SetSummonIndex(ConfigEnums.SummonRarityType rarity, int value)
	{
	}

	internal int GetSummonIndex(ConfigEnums.SummonRarityType rarity)
	{
		return 0;
	}
}
