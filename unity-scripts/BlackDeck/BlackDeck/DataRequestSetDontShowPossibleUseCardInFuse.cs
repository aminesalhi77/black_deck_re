namespace BlackDeck;

public class DataRequestSetDontShowPossibleUseCardInFuse : BaseRequest<DataRequestSetDontShowPossibleUseCardInFuse, DataResultSetDontShowPossibleUseCardInFuse>
{
	public bool NewState;

	public DataRequestSetDontShowPossibleUseCardInFuse(bool newState)
	{
	}
}
