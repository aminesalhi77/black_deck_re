namespace BlackDeck.Config;

public class TownHallCardClassConfig : IConfigTownHallCardClass, ISerializationCallbackReceiver
{
	[FromCsv("ClassStrengthBonus")]
	[SerializeField]
	private int classStrengthBonus; //Field offset: 0x10
	[FromCsv("ClassPointsPrice")]
	[SerializeField]
	private int classPointsPrice; //Field offset: 0x14
	private ObscuredInt _classStrengthBonus; //Field offset: 0x18
	private ObscuredInt _classPointsPrice; //Field offset: 0x2C

	private override int BlackDeck.IConfigTownHallCardClass.ClassPointsPrice
	{
		private get { } //Length: 48
	}

	private override int BlackDeck.IConfigTownHallCardClass.ClassStrengthBonus
	{
		private get { } //Length: 48
	}

	public TownHallCardClassConfig() { }

	private override int BlackDeck.IConfigTownHallCardClass.get_ClassPointsPrice() { }

	private override int BlackDeck.IConfigTownHallCardClass.get_ClassStrengthBonus() { }

	public bool IsValid() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

}

