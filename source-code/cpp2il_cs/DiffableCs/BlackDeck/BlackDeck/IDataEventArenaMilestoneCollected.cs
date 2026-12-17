namespace BlackDeck;

public interface IDataEventArenaMilestoneCollected : IDataEventBase, IEventBase
{

	public bool IsAutoCollect
	{
		 get { } //Length: 0
	}

	public int LostBattles
	{
		 get { } //Length: 0
	}

	public int MilestoneTier
	{
		 get { } //Length: 0
	}

	public bool get_IsAutoCollect() { }

	public int get_LostBattles() { }

	public int get_MilestoneTier() { }

}

