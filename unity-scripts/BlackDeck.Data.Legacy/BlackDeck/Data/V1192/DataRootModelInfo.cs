using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace BlackDeck.Data.V1192;

[Serializable]
public sealed class DataRootModelInfo
{
	[JsonProperty("PlayerID")]
	public string PlayerID;

	[JsonProperty("PlayerName")]
	public string PlayerName;

	[JsonProperty("IsNameChanged")]
	public bool IsNameChanged;

	[JsonProperty("AvatarIndex")]
	public int AvatarIndex;

	[JsonProperty("Decks")]
	public DataModelDecks Decks;

	[JsonProperty("Stages")]
	public Dictionary<string, bool> Stages;

	[JsonProperty("FavoritesCards")]
	public List<string> FavoritesCards;

	[JsonProperty("NeedShowWindow")]
	public Dictionary<ConfigEnums.LockFeature, bool> NeedShowWindow;
}
