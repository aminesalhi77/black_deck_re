namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
public class ConfigLiveOpsEventMetaData
{
	[FromCsv("%LocalizationKey")]
	[JsonIgnore]
	[SerializeField]
	internal string localizationKey; //Field offset: 0x10
	[FromCsv("ListImage")]
	[JsonIgnore]
	[SerializeField]
	internal string listImage; //Field offset: 0x18
	[FromCsv("PopupImage")]
	[JsonIgnore]
	[SerializeField]
	internal string popupImage; //Field offset: 0x20
	[FromCsv("EventIcon")]
	[JsonIgnore]
	[SerializeField]
	internal string eventIcon; //Field offset: 0x28
	[FromCsv("EventPointsIcon")]
	[JsonIgnore]
	[SerializeField]
	internal string eventPointsIcon; //Field offset: 0x30
	[FromCsv("SummonType")]
	[JsonIgnore]
	[SerializeField]
	internal string summonType; //Field offset: 0x38
	[FromCsv("Counter")]
	[JsonIgnore]
	[SerializeField]
	internal int counter; //Field offset: 0x40
	[FromCsv("Multiplier")]
	[JsonIgnore]
	[SerializeField]
	internal float multiplier; //Field offset: 0x44
	[FromCsv("MinStage")]
	[JsonIgnore]
	[SerializeField]
	internal int minStage; //Field offset: 0x48
	[FromCsv("MinDeckPower")]
	[JsonIgnore]
	[SerializeField]
	internal int minDeckPower; //Field offset: 0x4C
	[FromCsv("MinArenaLeague")]
	[JsonIgnore]
	[SerializeField]
	internal Leagues minArenaLeague; //Field offset: 0x50
	[FromCsv("LeaderboardSize")]
	[JsonIgnore]
	[SerializeField]
	internal int leaderboardSize; //Field offset: 0x54
	[FromCsv("BackListImageColor")]
	[JsonIgnore]
	[SerializeField]
	internal Color backListImageColor; //Field offset: 0x58
	[FromCsv("PointsLimitMult")]
	[JsonIgnore]
	[SerializeField]
	internal int pointsLimitMult; //Field offset: 0x68
	[FromCsv("Exist6StarsCard")]
	[JsonIgnore]
	[SerializeField]
	internal bool exist6StarsCard; //Field offset: 0x6C
	[FromCsv("ShopEventId")]
	[JsonIgnore]
	[SerializeField]
	internal string shopEventId; //Field offset: 0x70
	[FromCsv("SoftCurrency")]
	[JsonIgnore]
	[SerializeField]
	internal string softCurrency; //Field offset: 0x78
	[FromCsv("MinActiveDay")]
	[JsonIgnore]
	[SerializeField]
	internal int minActiveDay; //Field offset: 0x80
	[FromCsv("MinRank")]
	[JsonIgnore]
	[SerializeField]
	internal int minRank; //Field offset: 0x84
	[HideInInspector]
	[JsonIgnore]
	[SerializeField]
	private string eventId; //Field offset: 0x88

	public ConfigLiveOpsEventMetaData() { }

}

