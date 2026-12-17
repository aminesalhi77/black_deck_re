using System;
using System.Collections.Generic;
using CodeStage.AntiCheat.ObscuredTypes;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public sealed class DataModelDecksBefore : DataModelBase
{
	[JsonProperty("PlayerDecks")]
	public Dictionary<string, DataModelDeck> Decks;

	[JsonProperty("FrozenDecks")]
	public Dictionary<string, DataModelDeck> FrozenDecks;

	[JsonProperty("sd")]
	internal Dictionary<ConfigEnums.DeckType, ObscuredInt> selectedDecks;

	[JsonIgnore]
	[ProtoMember(1, Name = "selectedDecks")]
	public IDictionary<int, int> selectedDecksProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ProtoMember(2, Name = "Decks")]
	[JsonIgnore]
	public IDictionary<string, DataModelDeck> DecksProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ProtoMember(3, Name = "FrozenDecks")]
	[JsonIgnore]
	public IDictionary<string, DataModelDeck> FrozenDecksProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[JsonConstructor]
	public DataModelDecksBefore()
	{
	}
}
