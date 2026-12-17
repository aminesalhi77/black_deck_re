namespace BlackDeck.UI;

public class TempleRaidingProgressPointData
{
	public enum ProgressState
	{
		None = 0,
		Active = 1,
		Complete = 2
	}

	public int Id { get; }

	public IDataModelItem Loot { get; }

	public ProgressState State { get; set; }

	public TempleRaidingProgressPointData(int id, IDataModelItem loot, ProgressState state)
	{
	}
}
