using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public class DataModelGodsBefore : DataModelBase
{
	[JsonProperty("Cards")]
	public List<DataModelCard> Cards;

	[JsonProperty("Shards")]
	public Dictionary<string, int> Shards;

	[JsonProperty("Decks")]
	public Dictionary<string, DataModelDeck> Decks;

	[JsonProperty("AltarsMultipliers")]
	public float[] AltarsMultipliers;

	[JsonProperty("NewFoundedCards")]
	public Dictionary<string, bool> NewFoundedCards;

	[ProtoMember(1, Name = "Cards")]
	[JsonIgnore]
	public List<DataModelCard> CardsProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ProtoMember(3, Name = "Shards")]
	[JsonIgnore]
	public Dictionary<string, int> ShardsProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ProtoMember(4, Name = "Decks")]
	[JsonIgnore]
	public Dictionary<string, DataModelDeck> DecksProto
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
	[ProtoMember(5, Name = "AltarsMultipliers")]
	public float[] AltarsMultipliersProto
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
	[ProtoMember(6, Name = "NewFoundedCards")]
	public Dictionary<string, bool> NewFoundedCardsProto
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
