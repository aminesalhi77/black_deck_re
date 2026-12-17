namespace BlackDeck;

[NullableContext(1)]
public interface IPVPFakeCardRarities
{

	public int DeckPower
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IPVPFakeCardRarity> Rarities
	{
		 get { } //Length: 0
	}

	public int get_DeckPower() { }

	public IReadOnlyList<IPVPFakeCardRarity> get_Rarities() { }

}

