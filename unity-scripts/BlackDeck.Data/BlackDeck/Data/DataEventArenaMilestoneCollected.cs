namespace BlackDeck.Data;

public sealed class DataEventArenaMilestoneCollected : IDataEventArenaMilestoneCollected, IDataEventBase, IEventBase
{
	public int LostBattles { get; set; }

	public int MilestoneTier { get; set; }

	public bool IsAutoCollect { get; set; }
}
