namespace BlackDeck.Config;

public class GemMineLevel : IGemMineLevel
{
	[FromCsv("UpgradePrice")]
	[SerializeField]
	internal int upgradePrice; //Field offset: 0x10
	[FromCsv("ResourcePerDay")]
	[SerializeField]
	internal int resourcePerDay; //Field offset: 0x14
	[FromCsv("ResourceCap")]
	[SerializeField]
	internal int resourceCap; //Field offset: 0x18

	private override int BlackDeck.IGemMineLevel.ResourceCap
	{
		private get { } //Length: 8
	}

	private override int BlackDeck.IGemMineLevel.UpgradePrice
	{
		private get { } //Length: 8
	}

	public GemMineLevel() { }

	private override int BlackDeck.IGemMineLevel.get_ResourceCap() { }

	private override int BlackDeck.IGemMineLevel.get_UpgradePrice() { }

	public override double GetRegenTime() { }

}

