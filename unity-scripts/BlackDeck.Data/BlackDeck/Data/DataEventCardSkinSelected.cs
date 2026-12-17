namespace BlackDeck.Data;

public sealed class DataEventCardSkinSelected : IDataEventCardSkinSelected, IDataEventBase, IEventBase
{
	public string CardId { get; }

	public string SkinIdBefore { get; }

	public string SkinIdAfter { get; }

	public DataEventCardSkinSelected(string cardId, string skinIdBefore, string skinIdAfter)
	{
	}
}
