using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace BlackDeck.Data.V1192;

[Serializable]
public sealed class DataModelDecks
{
	[JsonProperty("PlayerDecks")]
	public Dictionary<string, DataModelDeck> Decks { get; set; }

	[JsonProperty("DefendDeck")]
	public string DefendDeck { get; set; }

	[JsonProperty("SelectedDeck")]
	public string SelectedDeck { get; set; }

	[JsonConstructor]
	public DataModelDecks()
	{
	}

	public DataModelDecks(Dictionary<string, DataModelDeck> decks)
	{
	}

	public DataModelDecks(string defendDeck, string selectedDeck, Dictionary<string, DataModelDeck> decks)
	{
	}
}
