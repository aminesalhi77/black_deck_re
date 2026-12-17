using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace BlackDeck.Data.V1192;

[Serializable]
public sealed class PackageGenerateLoot
{
	[JsonProperty("Loot")]
	public List<DataModelItem> Loot;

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
