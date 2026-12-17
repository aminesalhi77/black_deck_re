namespace BlackDeck;

public interface IAbilityCard : ICardBase, IResourceItem
{

	public int Rarity
	{
		 get { } //Length: 0
	}

	public int get_Rarity() { }

}

