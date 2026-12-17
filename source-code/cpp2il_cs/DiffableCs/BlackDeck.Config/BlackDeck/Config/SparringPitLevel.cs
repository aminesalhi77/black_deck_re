namespace BlackDeck.Config;

public class SparringPitLevel : ISparringPitLevel
{
	[FromCsv("UpgradePrice")]
	[SerializeField]
	private int upgradePrice; //Field offset: 0x10
	[FromCsv("Rank1")]
	[SerializeField]
	private int rank1; //Field offset: 0x14
	[FromCsv("Rank2")]
	[SerializeField]
	private int rank2; //Field offset: 0x18
	[FromCsv("Rank3")]
	[SerializeField]
	private int rank3; //Field offset: 0x1C
	[FromCsv("Rank4")]
	[SerializeField]
	private int rank4; //Field offset: 0x20
	[FromCsv("Rank5")]
	[SerializeField]
	private int rank5; //Field offset: 0x24
	[FromCsv("Rank6")]
	[SerializeField]
	private int rank6; //Field offset: 0x28

	private override int BlackDeck.ISparringPitLevel.UpgradePrice
	{
		private get { } //Length: 8
	}

	public SparringPitLevel() { }

	private override int BlackDeck.ISparringPitLevel.get_UpgradePrice() { }

	public override double GetRegenTime(int rank) { }

	public override int GetSpeedByRank(int rank) { }

}

