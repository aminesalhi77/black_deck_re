namespace BlackDeck;

public sealed class DataRequestAssignCardSkin : BaseRequest<DataRequestAssignCardSkin, DataRequestAssignCardSkinResult>
{
	public string CardId { get; }

	public string CardSkinId { get; }

	public DataRequestAssignCardSkin(string cardId, string cardSkinId)
	{
	}
}
