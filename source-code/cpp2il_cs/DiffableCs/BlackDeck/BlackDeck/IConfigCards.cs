namespace BlackDeck;

[NullableContext(1)]
public interface IConfigCards
{

	public IReadOnlyList<IConfigCard> GetCardsConfigs
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IConfigCard> get_GetCardsConfigs() { }

}

