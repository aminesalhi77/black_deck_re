using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public sealed class DataRootModelGodsDecks : DataRootModelBase, IDataModelGodsDecks
{
	[JsonProperty("Decks")]
	public Dictionary<string, DataModelDeck> Decks;

	[JsonIgnore]
	[ProtoMember(1, Name = "Decks")]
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
	IReadOnlyDictionary<string, IDataModelDeck> IDataModelGodsDecks.Decks => null;

	public bool HasDeck(string deckName)
	{
		return false;
	}

	public IDataModelDeck GetDeck(string deckName)
	{
		return null;
	}

	public void CopyDeck(string deckId, IDataModelDeck deck)
	{
	}
}
