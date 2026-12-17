using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public class DataRootModelSeeds : DataRootModelBase, IDataModelSeeds
{
	[JsonProperty("BaseSeed")]
	public int BaseSeed;

	[JsonProperty("Seeds")]
	public Dictionary<string, int> Seeds;

	[ProtoMember(1, Name = "BaseSeed")]
	[JsonIgnore]
	public int BaseSeedProto
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[ProtoMember(2, Name = "Seeds")]
	[JsonIgnore]
	public Dictionary<string, int> SeedsProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public DataRootModelSeeds()
	{
	}

	public DataRootModelSeeds(string playerId)
	{
	}

	internal int GenerateSeed<T>() where T : IDataRequest
	{
		return 0;
	}

	public int GetSeed<T>() where T : IDataRequest
	{
		return 0;
	}
}
