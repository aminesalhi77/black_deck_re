namespace BlackDeck;

[NullableContext(1)]
public interface IAscensionPrice
{

	public int Ascension
	{
		 get { } //Length: 0
	}

	public AttackTypes AttackType
	{
		 get { } //Length: 0
	}

	public bool IsHero
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IResourcePrice> PriceItems
	{
		 get { } //Length: 0
	}

	public RarityType Rarity
	{
		 get { } //Length: 0
	}

	public int get_Ascension() { }

	public AttackTypes get_AttackType() { }

	public bool get_IsHero() { }

	public IReadOnlyList<IResourcePrice> get_PriceItems() { }

	public RarityType get_Rarity() { }

}

