namespace BlackDeck.Data;

public class DataEventGemMineUpgraded : IDataEventGemMineUpgraded, IDataEventBase, IEventBase
{
	public int Level { get; set; }
}
