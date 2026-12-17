using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace BlackDeck.Data.V1192;

[Serializable]
public sealed class DataModelCard
{
	[JsonProperty("id")]
	public string id { get; private set; }

	[JsonProperty("configId")]
	public string configId { get; private set; }

	[JsonProperty("fqtn")]
	public string fqtn { get; private set; }

	[JsonProperty("isOld")]
	public bool isOld { get; private set; }

	[JsonProperty("experience")]
	public int exp { get; private set; }

	[JsonProperty("level")]
	public int level { get; private set; }

	[JsonProperty("rank")]
	public int rank { get; private set; }

	[JsonProperty("ascension")]
	public int ascension { get; private set; }

	[JsonProperty("nfuCount")]
	public int nftNumber { get; private set; }

	[JsonProperty("abilities")]
	public List<int> abilities { get; private set; }

	[JsonProperty("equipments")]
	public List<DataModelEquipment> equipments { get; private set; }

	internal DataModelCard()
	{
	}

	public DataModelCard(string configId, string id)
	{
	}

	public DataModelCard(string id, string configId, bool isOld, int exp, int level, int rank, int ascension, string fqtn, int nftNumber, List<int> abilities, List<DataModelEquipment> equipments)
	{
	}
}
