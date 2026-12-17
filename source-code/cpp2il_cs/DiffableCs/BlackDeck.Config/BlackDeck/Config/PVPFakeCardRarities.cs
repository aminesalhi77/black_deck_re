namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
public class PVPFakeCardRarities : IPVPFakeCardRarities
{
	[SerializeField]
	private int deckPower; //Field offset: 0x10
	[SerializeField]
	private List<PVPFakeCardRarity> rarities; //Field offset: 0x18

	public override int DeckPower
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<IPVPFakeCardRarity> Rarities
	{
		 get { } //Length: 8
	}

	public PVPFakeCardRarities() { }

	public override int get_DeckPower() { }

	public override IReadOnlyList<IPVPFakeCardRarity> get_Rarities() { }

}

