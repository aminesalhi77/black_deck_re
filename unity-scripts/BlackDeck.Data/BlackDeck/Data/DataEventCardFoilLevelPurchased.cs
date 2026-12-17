namespace BlackDeck.Data;

public sealed class DataEventCardFoilLevelPurchased : IDataEventCardFoilLevelPurchased, IDataEventBase, IEventBase
{
	public string CardId { get; }

	public string Source { get; }

	public int LevelsCount { get; }

	public int TotalPrice { get; }

	public bool IsMaxUpgrade { get; }

	public DataEventCardFoilLevelPurchased(string cardId, string source, int levelsCount, int totalPrice, bool isMaxUpgrade)
	{
	}
}
