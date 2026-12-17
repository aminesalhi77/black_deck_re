namespace BlackDeck;

public interface IDataEventLevelUp : IDataEventBase, IEventBase
{
	int LevelFrom { get; }

	int LevelTo { get; }
}
