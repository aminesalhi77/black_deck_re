namespace BlackDeck.Data;

public interface IDataEventGemMineUpgraded : IDataEventBase, IEventBase
{
	int Level { get; }
}
