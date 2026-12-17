namespace BlackDeck.Data;

public sealed class DataEventCardFoilReset : IDataEventCardFoilReset, IDataEventBase, IEventBase
{
	public int ResetLevelsCount { get; }

	public int ReturnEssenceAmount { get; }

	public int LeftFoilCardsCount { get; }

	public string CardId { get; }

	public SourceData Source { get; }

	public DataEventCardFoilReset(int resetLevelsCount, int returnEssenceAmount, int leftFoilCardsCount, string cardId, SourceData source)
	{
	}
}
