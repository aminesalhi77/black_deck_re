namespace BlackDeck;

public class DataRequestSetIsUsingFastSacrificeRareCards : BaseRequest<DataRequestSetIsUsingFastSacrificeRareCards, DataResultSetIsUsingFastSacrificeRareCards>
{
	public bool NewState;

	public DataRequestSetIsUsingFastSacrificeRareCards(bool newState)
	{
	}
}
