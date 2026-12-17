using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public sealed class PackageGenerateLoot : DataModelBase, IPackageGenerateLoot
{
	[JsonProperty("Loot")]
	public List<DataModelItem> Loot;

	[JsonIgnore]
	IReadOnlyList<IDataModelItem> IPackageGenerateLoot.Loot => null;

	[JsonIgnore]
	[ProtoMember(1, Name = "Loot")]
	public List<DataModelItem> LootProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public PackageGenerateLoot()
	{
	}

	public PackageGenerateLoot(List<DataModelItem> loot)
	{
	}

	public PackageGenerateLoot(PackageGenerateLoot packageGenerate)
	{
	}
}
