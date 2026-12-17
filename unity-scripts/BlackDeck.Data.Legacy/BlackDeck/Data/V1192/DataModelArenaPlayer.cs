using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace BlackDeck.Data.V1192;

[Serializable]
public sealed class DataModelArenaPlayer
{
	[JsonProperty("Id")]
	internal string Id;

	[JsonProperty("Name")]
	internal string Name;

	[JsonProperty("Avatar")]
	internal string Avatar;

	[JsonProperty("Rank")]
	internal int Rank;

	[JsonProperty("Position")]
	internal int Position;

	[JsonProperty("Bot")]
	internal bool Bot;

	[JsonProperty("Cups")]
	public int Cups;

	[JsonProperty("League")]
	internal DataTypes.Leagues League;

	[JsonProperty("Faction")]
	internal Dictionary<ConfigEnums.FractionType, int> Faction;

	[JsonProperty("CardsAttack")]
	internal List<DataModelCard> CardsAttack;

	[JsonProperty("CardsDefend")]
	internal List<DataModelCard> CardsDefend;

	[JsonProperty("DeckPowerDefend")]
	public int DeckPowerDefend;

	[JsonProperty("IsDefendTime")]
	public bool IsDefendTime;
}
