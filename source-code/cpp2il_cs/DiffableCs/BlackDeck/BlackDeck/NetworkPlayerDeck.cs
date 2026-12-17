namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class NetworkPlayerDeck : IEquatable<NetworkPlayerDeck>
{
	[JsonProperty("deck_id")]
	private string deckId; //Field offset: 0x10
	[JsonProperty("user_id")]
	private string userId; //Field offset: 0x18
	[JsonProperty("version_id")]
	private int versionId; //Field offset: 0x20
	[JsonProperty("deck_type")]
	private string deckType; //Field offset: 0x28
	[JsonProperty("power")]
	private int power; //Field offset: 0x30
	[JsonProperty("cards")]
	private string cards; //Field offset: 0x38
	[JsonProperty("hash")]
	private string hash; //Field offset: 0x40
	[JsonProperty("meta")]
	private string meta; //Field offset: 0x48
	[JsonProperty("townhall")]
	private string townhall; //Field offset: 0x50
	[JsonProperty("league")]
	private int league; //Field offset: 0x58
	[JsonProperty("altars_multipliers")]
	private Single[] altarsMultipliers; //Field offset: 0x60
	[JsonProperty("card_classes")]
	private string cardClasses; //Field offset: 0x68
	[JsonProperty("traits")]
	private string traits; //Field offset: 0x70
	[JsonProperty("card_skins")]
	private string cardSkins; //Field offset: 0x78
	[JsonIgnore]
	private NetworkPlayerDeckMeta _meta; //Field offset: 0x80

	[JsonIgnore]
	public Single[] AltarsMultipliers
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public string CardClasses
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public string Cards
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public string CardSkins
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public string DeckId
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public string DeckType
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public string Hash
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public int League
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public NetworkPlayerDeckMeta Meta
	{
		 get { } //Length: 312
	}

	[JsonIgnore]
	public string Townhall
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public string Traits
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public int VersionId
	{
		 get { } //Length: 8
	}

	public NetworkPlayerDeck(string userId, int versionId, string deckType, int power, string cards, string townhall, int league, Single[] altarsMultipliers, string cardClasses, string traits, string cardSkins, string deckId = null, List<String> deadCards = null) { }

	[JsonConstructor]
	public NetworkPlayerDeck() { }

	public override bool Equals(NetworkPlayerDeck other) { }

	private bool EqualsAltarsMultipliers(Single[] otherAltarsMultipliers) { }

	public Single[] get_AltarsMultipliers() { }

	public string get_CardClasses() { }

	public string get_Cards() { }

	public string get_CardSkins() { }

	public string get_DeckId() { }

	public string get_DeckType() { }

	public string get_Hash() { }

	public int get_League() { }

	public NetworkPlayerDeckMeta get_Meta() { }

	public string get_Townhall() { }

	public string get_Traits() { }

	public int get_VersionId() { }

	public bool IsAltarMultipliersEmpty() { }

	public bool IsCardSkinsEmpty() { }

	public bool IsTraitsEmpty() { }

}

