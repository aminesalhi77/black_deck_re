namespace BlackDeck;

public interface IDataLootEvent : IDataLootStage, IDataLoot
{
	int VisibleLootCount { get; }
}
