namespace BlackDeck;

public interface IDataEventArenaMilestoneCollected : IDataEventBase, IEventBase
{
	int LostBattles { get; }

	int MilestoneTier { get; }

	bool IsAutoCollect { get; }
}
