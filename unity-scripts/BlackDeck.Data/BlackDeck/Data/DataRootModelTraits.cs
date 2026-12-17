using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public sealed class DataRootModelTraits : DataRootModelBase, IDataModelTraits
{
	private Dictionary<string, int> _traits;

	[JsonProperty("Traits")]
	internal List<DataModelTrait> traits;

	[JsonIgnore]
	[ProtoMember(1, Name = "Traits")]
	public List<DataModelTrait> TraitsProto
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
	public IReadOnlyList<IDataModelTrait> Traits => null;

	public int GetTraitLevel(string cardId)
	{
		return 0;
	}

	[JsonConstructor]
	public DataRootModelTraits()
	{
	}

	public DataRootModelTraits(List<DataModelTrait> traits)
	{
	}

	public void UpdateTraitLevel(string cardId, int level)
	{
	}
}
