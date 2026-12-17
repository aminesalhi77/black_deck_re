namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
public class AntiCheatGroupConfig
{
	[FromCsv("%Group")]
	[SerializeField]
	private string group; //Field offset: 0x10
	[FromCsv("ActiveDayMult")]
	[SerializeField]
	private float activeDayMult; //Field offset: 0x18
	[FromCsv("ActivityTimeMult")]
	[SerializeField]
	private float activityTimeMult; //Field offset: 0x1C
	[FromCsv("LTVUSDMult")]
	[SerializeField]
	private float ltvUsdMult; //Field offset: 0x20
	[FromCsv("AdMult")]
	[SerializeField]
	private float adMult; //Field offset: 0x24
	[FromCsv("MultiplierMistrust")]
	[SerializeField]
	private float multiplierMistrust; //Field offset: 0x28
	[FromCsv("MultiplierCheater")]
	[SerializeField]
	private float multiplierCheater; //Field offset: 0x2C
	[FromCsv("AddValue")]
	[SerializeField]
	private float addValue; //Field offset: 0x30

	public float ActiveDayMult
	{
		 get { } //Length: 8
	}

	public float ActivityTimeMult
	{
		 get { } //Length: 8
	}

	public float AddValue
	{
		 get { } //Length: 8
	}

	public float AdMult
	{
		 get { } //Length: 8
	}

	public string Group
	{
		 get { } //Length: 8
	}

	public float LtvUsdMult
	{
		 get { } //Length: 8
	}

	public float MultiplierCheater
	{
		 get { } //Length: 8
	}

	public float MultiplierMistrust
	{
		 get { } //Length: 8
	}

	public AntiCheatGroupConfig() { }

	public float get_ActiveDayMult() { }

	public float get_ActivityTimeMult() { }

	public float get_AddValue() { }

	public float get_AdMult() { }

	public string get_Group() { }

	public float get_LtvUsdMult() { }

	public float get_MultiplierCheater() { }

	public float get_MultiplierMistrust() { }

}

