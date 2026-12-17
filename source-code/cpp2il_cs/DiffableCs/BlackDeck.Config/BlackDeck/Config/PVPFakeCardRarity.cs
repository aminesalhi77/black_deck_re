namespace BlackDeck.Config;

public class PVPFakeCardRarity : IPVPFakeCardRarity
{
	[SerializeField]
	private RarityType rarity; //Field offset: 0x10
	[SerializeField]
	private int weight; //Field offset: 0x14

	public override RarityType Rarity
	{
		 get { } //Length: 8
	}

	public override int Weight
	{
		 get { } //Length: 8
	}

	public PVPFakeCardRarity() { }

	public override RarityType get_Rarity() { }

	public override int get_Weight() { }

}

