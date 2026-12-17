namespace BlackDeck.Data;

public sealed class DataEventCardSkinAssigned : IDataEventCardSkinAssigned, IDataEventBase, IEventBase
{
	public string SkinId { get; }

	public string CardId { get; }

	public DataEventCardSkinAssigned(string skinId, string cardId)
	{
	}
}
