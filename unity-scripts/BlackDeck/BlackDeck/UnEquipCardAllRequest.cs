namespace BlackDeck;

public class UnEquipCardAllRequest : BaseRequest<UnEquipCardAllRequest, UnEquipCardAllResult>
{
	public ConfigEnums.DeckType DeckType;

	public int DeckCount;

	public string CardId;
}
