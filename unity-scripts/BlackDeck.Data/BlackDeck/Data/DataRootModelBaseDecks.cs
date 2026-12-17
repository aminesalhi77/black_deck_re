using System;
using System.Collections.Generic;
using CodeStage.AntiCheat.ObscuredTypes;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public sealed class DataRootModelBaseDecks : DataRootModelBase, IDataModelDecks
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

	[JsonIgnore]
	[ProtoMember(3, Name = "FrozenDecks")]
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

	[JsonIgnore]
	IReadOnlyDictionary<string, IDataModelDeck> IDataModelDecks.Decks => null;

	[JsonIgnore]
	IReadOnlyDictionary<string, IDataModelDeck> IDataModelDecks.FrozenDecks => null;

	[JsonIgnore]
	public string SelectedDeck => null;

	[JsonIgnore]
	public string DefendDeck => null;

	[JsonIgnore]
	public string SelectedGuildBossDeck => null;

	[JsonIgnore]
	public string SelectedGuildWarAttackDeck => null;

	[JsonIgnore]
	public string SelectedGuildWarDefendDeck => null;

	[JsonIgnore]
	public string SelectedGuildWarGodsAttackDeck => null;

	[JsonConstructor]
	public DataRootModelBaseDecks()
	{
	}

	public DataRootModelBaseDecks(Dictionary<string, DataModelDeck> decks)
	{
	}

	public DataRootModelBaseDecks(Dictionary<string, DataModelDeck> decks, int selectedDeckIndex, int defendDeckIndex)
	{
	}

	public bool HasDeck(string deckName)
	{
		return false;
	}

	public IDataModelDeck GetDeck(string deckName)
	{
		return null;
	}

	public IDataModelDeck GetFrozenDeck(string deckName)
	{
		return null;
	}

	public int GetSelectedDeckIndex(ConfigEnums.DeckType deckType)
	{
		return 0;
	}

	public string GetSelectedDeck(ConfigEnums.DeckType deckType)
	{
		return null;
	}

	public void CopyDeck(string deckId, IDataModelDeck deck)
	{
	}

	public void SetupStartDecks(Dictionary<string, DataModelDeck> decks)
	{
	}
}
