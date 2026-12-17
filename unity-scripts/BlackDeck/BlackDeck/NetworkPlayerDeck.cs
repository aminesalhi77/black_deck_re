using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace BlackDeck;

[Serializable]
public class NetworkPlayerDeck : IEquatable<NetworkPlayerDeck>
{
	[JsonProperty("deck_id")]
	private string deckId;

	[JsonProperty("user_id")]
	private string userId;

	[JsonProperty("version_id")]
	private int versionId;

	[JsonProperty("deck_type")]
	private string deckType;

	[JsonProperty("power")]
	private int power;

	[JsonProperty("cards")]
	private string cards;

	[JsonProperty("hash")]
	private string hash;

	[JsonProperty("meta")]
	private string meta;

	[JsonProperty("townhall")]
	private string townhall;

	[JsonProperty("league")]
	private int league;

	[JsonProperty("altars_multipliers")]
	private float[] altarsMultipliers;

	[JsonProperty("card_classes")]
	private string cardClasses;

	[JsonProperty("traits")]
	private string traits;

	[JsonProperty("card_skins")]
	private string cardSkins;

	[JsonIgnore]
	private NetworkPlayerDeckMeta _meta;

	[JsonIgnore]
	public string DeckId => null;

	[JsonIgnore]
	public string DeckType => null;

	[JsonIgnore]
	public string Cards => null;

	[JsonIgnore]
	public string Hash => null;

	[JsonIgnore]
	public int VersionId => 0;

	[JsonIgnore]
	public int League => 0;

	[JsonIgnore]
	public string Townhall => null;

	[JsonIgnore]
	public float[] AltarsMultipliers => null;

	[JsonIgnore]
	public string CardClasses => null;

	[JsonIgnore]
	public string Traits => null;

	[JsonIgnore]
	public string CardSkins => null;

	[JsonIgnore]
	public NetworkPlayerDeckMeta Meta => null;

	[JsonConstructor]
	public NetworkPlayerDeck()
	{
	}

	public NetworkPlayerDeck(string userId, int versionId, string deckType, int power, string cards, string townhall, int league, float[] altarsMultipliers, string cardClasses, string traits, string cardSkins, string deckId = null, List<string> deadCards = null)
	{
	}

	public bool Equals(NetworkPlayerDeck other)
	{
		return false;
	}

	public bool IsAltarMultipliersEmpty()
	{
		return false;
	}

	public bool IsTraitsEmpty()
	{
		return false;
	}

	public bool IsCardSkinsEmpty()
	{
		return false;
	}

	private bool EqualsAltarsMultipliers(float[] otherAltarsMultipliers)
	{
		return false;
	}
}
