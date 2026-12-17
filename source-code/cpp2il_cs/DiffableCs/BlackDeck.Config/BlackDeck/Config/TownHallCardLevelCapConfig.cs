namespace BlackDeck.Config;

public class TownHallCardLevelCapConfig : IConfigTownHallCardLevelCap, ISerializationCallbackReceiver
{
	[FromCsv("CardBonusLevel")]
	[SerializeField]
	private int cardBonusLevel; //Field offset: 0x10
	[FromCsv("LevelPointsPrice")]
	[SerializeField]
	private int levelPointsPrice; //Field offset: 0x14
	private ObscuredInt _cardBonusLevel; //Field offset: 0x18
	private ObscuredInt _levelPointsPrice; //Field offset: 0x2C

	public override int CardBonusLevel
	{
		 get { } //Length: 48
	}

	public override int LevelPointsPrice
	{
		 get { } //Length: 48
	}

	public TownHallCardLevelCapConfig() { }

	public override int get_CardBonusLevel() { }

	public override int get_LevelPointsPrice() { }

	public bool IsValid() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

}

