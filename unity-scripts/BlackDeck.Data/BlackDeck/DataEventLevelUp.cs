namespace BlackDeck;

public sealed class DataEventLevelUp : IDataEventLevelUp, IDataEventBase, IEventBase
{
	public int LevelFrom { get; set; }

	public int LevelTo { get; set; }
}
