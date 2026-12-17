using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace BlackDeck.Data.V1192;

[Serializable]
public sealed class DataModelDeck
{
	[JsonProperty("DeckName")]
	public string DeckName { get; set; }

	[JsonProperty("LeaderID")]
	public string LeaderID { get; set; }

	[JsonProperty("CardsIds")]
	public List<string> CardsIds { get; set; }

	[JsonConstructor]
	public DataModelDeck()
	{
	}

	public DataModelDeck(DataModelDeck other)
	{
	}

	public DataModelDeck(string deckName)
	{
	}

	public DataModelDeck(string deckName, string leaderId, List<string> cardsIDs)
	{
	}
}
