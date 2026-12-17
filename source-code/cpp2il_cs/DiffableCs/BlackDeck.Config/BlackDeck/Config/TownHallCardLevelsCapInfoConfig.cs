namespace BlackDeck.Config;

public class TownHallCardLevelsCapInfoConfig : IConfigTownHallCardLevelsCap, ISerializationCallbackReceiver
{
	[FromCsv("%EpicCardMaxBonusLevel")]
	[SerializeField]
	private int epicCardMaxBonusLevel; //Field offset: 0x10
	[FromCsv("%LegendaryCardMaxBonusLevel")]
	[SerializeField]
	private int legendaryCardMaxBonusLevel; //Field offset: 0x14
	private ObscuredInt _epicCardMaxBonusLevel; //Field offset: 0x18
	private ObscuredInt _legendaryCardMaxBonusLevel; //Field offset: 0x2C

	public override int EpicCardMaxBonusLevel
	{
		 get { } //Length: 48
	}

	public override int LegendaryCardMaxBonusLevel
	{
		 get { } //Length: 48
	}

	public TownHallCardLevelsCapInfoConfig() { }

	public override int get_EpicCardMaxBonusLevel() { }

	public override int get_LegendaryCardMaxBonusLevel() { }

	public bool IsValid() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

}

