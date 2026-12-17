namespace BlackDeck;

public sealed class DataRequestSelectCardSkin : BaseRequest<DataRequestSelectCardSkin, DataRequestSelectCardSkinResult>
{
	public string CardId { get; }

	public string CardSkinId { get; }

	public bool IsDefault { get; }

	public DataRequestSelectCardSkin(string cardId, string cardSkinId, bool isDefault)
	{
	}
}
