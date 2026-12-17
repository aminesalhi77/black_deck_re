namespace BlackDeck;

public class ChangeSelectedDeckRequest : BaseRequest<ChangeSelectedDeckRequest, ChangeSelectedDeckRequestResult>
{
	public ConfigEnums.DeckType DeckType;

	public int DeckIndex;
}
