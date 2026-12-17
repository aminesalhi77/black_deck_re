namespace BlackDeck;

public class DataRequestSetDontShowSacrificeCardSkins : BaseRequest<DataRequestSetDontShowSacrificeCardSkins, DataResultSetDontShowSacrificeCardSkins>
{
	public bool NewState;

	public DataRequestSetDontShowSacrificeCardSkins(bool newState)
	{
	}
}
