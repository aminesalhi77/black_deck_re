using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using CodeStage.AntiCheat.ObscuredTypes;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public sealed class DataModelArenaPlayer : DataModelBase, IDataModelArenaPlayer
{
	[JsonProperty("Id")]
	internal string id;

	[JsonProperty("Name")]
	internal string name;

	[JsonProperty("Avatar")]
	internal string avatar;

	[JsonProperty("Rank")]
	internal ObscuredInt rank;

	[JsonProperty("Position")]
	internal ObscuredInt position;

	[JsonProperty("Bot")]
	internal ObscuredBool bot;

	[JsonProperty("Cups")]
	public ObscuredInt cups;

	[JsonProperty("League")]
	internal DataTypes.Leagues league;

	[JsonProperty("Faction")]
	internal Dictionary<ConfigEnums.FractionType, ObscuredInt> faction;

	[JsonProperty("CardsAttack")]
	internal List<DataModelCard> cardsAttackData;

	[JsonProperty("CardsDefend")]
	internal List<DataModelCard> cardsDefendData;

	[JsonProperty("DeckPowerDefend")]
	public ObscuredInt deckPowerDefend;

	[JsonProperty("HistoricalDeckPower")]
	public ObscuredInt historicalDeckPower;

	[JsonProperty("IsDefendTime")]
	public ObscuredBool isDefendTime;

	[JsonProperty("Difficulty")]
	public DataTypes.PlayerDifficulty difficulty;

	[JsonProperty("LastSyncTime")]
	private ObscuredLong lastSyncTime;

	[JsonProperty("Subscription")]
	private ObscuredBool subscription;

	[JsonProperty("CardClasses")]
	private List<DataModelCardClass> cardClasses;

	[JsonProperty("Traits")]
	private List<DataModelTrait> traits;

	[JsonProperty("CardSkins")]
	private Dictionary<string, List<NetworkPlayerDeckCardSkin>> cardSkins;

	[JsonIgnore]
	public string Id => null;

	[JsonIgnore]
	public int Cups => 0;

	[JsonIgnore]
	public int Rank => 0;

	[JsonIgnore]
	public string Name => null;

	[JsonIgnore]
	public string Avatar => null;

	[JsonIgnore]
	public bool IsDefendTime => false;

	[JsonIgnore]
	public int Position => 0;

	[JsonIgnore]
	public DataTypes.Leagues League => DataTypes.Leagues.Unknown;

	[JsonIgnore]
	public IReadOnlyDictionary<ConfigEnums.FractionType, int> Faction => null;

	[JsonIgnore]
	public IReadOnlyDictionary<ConfigEnums.CardClassType, int> CardClasses => null;

	[JsonIgnore]
	public IReadOnlyDictionary<string, int> Traits => null;

	[JsonIgnore]
	public IReadOnlyDictionary<string, List<NetworkPlayerDeckCardSkin>> CardSkins => null;

	[JsonIgnore]
	public long LastSyncTime => 0L;

	[JsonIgnore]
	public long TimeServer { get; private set; }

	[JsonIgnore]
	public IReadOnlyList<IDataModelCard> Cards0 { get; set; }

	[JsonIgnore]
	public IReadOnlyList<IDataModelCard> Cards1 { get; set; }

	[JsonIgnore]
	public IReadOnlyList<IDataModelCard> Cards2 { get; set; }

	[JsonIgnore]
	public IReadOnlyList<IDataModelCard> CardsGods0 { get; set; }

	[JsonIgnore]
	public IReadOnlyList<IDataModelCard> CardsGods1 { get; set; }

	[JsonIgnore]
	public IReadOnlyList<IDataModelCard> CardsGods2 { get; set; }

	[JsonIgnore]
	private float[] AltarsMultipliers { get; set; }

	[JsonIgnore]
	public bool IsSubscription => false;

	[JsonIgnore]
	public IReadOnlyList<IDataModelCard> CardsAttackData => null;

	[JsonIgnore]
	public int DeckPowerDefend => 0;

	[JsonIgnore]
	public int HistoricalDeckPower => 0;

	[JsonIgnore]
	public bool Bot => false;

	[JsonIgnore]
	public DataTypes.PlayerDifficulty Difficulty => DataTypes.PlayerDifficulty.None;

	[JsonIgnore]
	public IReadOnlyList<IDataModelCard> CardsDefendData => null;

	[JsonIgnore]
	[ProtoMember(1, Name = "id")]
	public string idProto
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
	[ProtoMember(2, Name = "name")]
	public string nameProto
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
	[ProtoMember(3, Name = "avatar")]
	public string avatarProto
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
	[ProtoMember(4, Name = "rank")]
	public int rankProto
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[JsonIgnore]
	[ProtoMember(5, Name = "position")]
	public int positionProto
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[ProtoMember(6, Name = "bot")]
	[JsonIgnore]
	public bool botProto
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[JsonIgnore]
	[ProtoMember(7, Name = "cups")]
	public int cupsProto
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[JsonIgnore]
	[ProtoMember(8, Name = "league")]
	public int leagueProto
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[ProtoMember(9, Name = "faction")]
	[JsonIgnore]
	public IDictionary<int, int> factionProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ProtoMember(10, Name = "cardsAttackData")]
	[JsonIgnore]
	public List<DataModelCard> cardsAttackDataProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ProtoMember(11, Name = "cardsDefendData")]
	[JsonIgnore]
	public List<DataModelCard> cardsDefendDataProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ProtoMember(12, Name = "deckPowerDefend")]
	[JsonIgnore]
	public int deckPowerDefendProto
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[JsonIgnore]
	[ProtoMember(13, Name = "historicalDeckPower")]
	public int historicalDeckPowerProto
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[ProtoMember(14, Name = "isDefendTime")]
	[JsonIgnore]
	public bool isDefendTimeProto
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[JsonIgnore]
	[ProtoMember(15, Name = "difficulty")]
	public int difficultyProto
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[ProtoMember(16, Name = "lastSyncTime")]
	[JsonIgnore]
	public long lastSyncTimeProto
	{
		get
		{
			return 0L;
		}
		set
		{
		}
	}

	[JsonIgnore]
	[ProtoMember(17, Name = "subscription")]
	public bool subscriptionProto
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[JsonIgnore]
	[ProtoMember(18, Name = "cardClasses")]
	public List<DataModelCardClass> cardClassesProto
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
	[ProtoMember(19, Name = "traits")]
	public List<DataModelTrait> traitsProto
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
	[ProtoMember(20, Name = "cardSkins")]
	public Dictionary<string, List<NetworkPlayerDeckCardSkin>> cardSkinsProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	internal void Update(DataModelArenaPlayer enemyInfo, bool setAttack, bool setDefend)
	{
	}

	public void LoadDecks(IReadOnlyList<string> deckIds, IReadOnlyList<NetworkPlayerDeck> decks)
	{
	}

	private void LoadTraits(List<NetworkPlayerDeck> decks)
	{
	}

	private void LoadCardSkins(List<NetworkPlayerDeck> decks)
	{
	}

	public float GetAltarsMultiplier(DataTypes.CardPropertyMultiplierType multiplierType)
	{
		return 0f;
	}

	public int GetTraitLevel(IConfigCard card, string cardId)
	{
		return 0;
	}

	public bool Equals(IDataModelArenaPlayer other)
	{
		return false;
	}

	[OnDeserialized]
	public void OnDeserializingMethod(StreamingContext context)
	{
	}
}
