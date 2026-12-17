using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public sealed class DataRootModelCardSkins : DataRootModelBase, IDataModelCardSkins
{
	[JsonProperty("Skins")]
	internal List<DataModelCardSkin> skins;

	[JsonIgnore]
	[ProtoMember(1, Name = "Skins")]
	public List<DataModelCardSkin> SkinsProto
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
	IReadOnlyList<IDataModelCardSkin> IDataModelCardSkins.CardSkins => null;

	IEnumerable<IDataModelCardSkin> IDataModelCardSkins.GetAttachedSkins(string cardId)
	{
		return null;
	}

	IDataModelCardSkin IDataModelCardSkins.GetAttachedSkin(string cardId, string skinId)
	{
		return null;
	}

	IDataModelCardSkin IDataModelCardSkins.GetSelectedSkinOnCard(string cardId)
	{
		return null;
	}

	IDataModelCardSkin IDataModelCardSkins.FindSkin(Func<IDataModelCardSkin, bool> predicate)
	{
		return null;
	}

	int IDataModelCardSkins.GetAvailableCountBySkinId(string skinId)
	{
		return 0;
	}

	[JsonConstructor]
	public DataRootModelCardSkins()
	{
	}

	internal IEnumerable<DataModelCardSkin> GetAttachedSkins(string cardId)
	{
		return null;
	}

	internal DataModelCardSkin GetSkin(string skinId)
	{
		return null;
	}

	internal DataModelCardSkin GetAttachedSkin(string cardId, string skinId)
	{
		return null;
	}

	internal DataModelCardSkin GetSelectedSkinOnCard(string cardId)
	{
		return null;
	}

	internal IEnumerable<DataModelCardSkin> FindSkins(Func<DataModelCardSkin, bool> predicate)
	{
		return null;
	}

	internal DataModelCardSkin FindSkin(Func<DataModelCardSkin, bool> predicate)
	{
		return null;
	}

	internal int GetAvailableCountBySkinId(string skinId)
	{
		return 0;
	}

	internal void AddSkin(string skinId)
	{
	}
}
