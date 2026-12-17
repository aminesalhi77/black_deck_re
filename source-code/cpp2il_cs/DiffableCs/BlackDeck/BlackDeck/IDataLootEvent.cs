namespace BlackDeck;

public interface IDataLootEvent : IDataLootStage, IDataLoot
{

	public int VisibleLootCount
	{
		 get { } //Length: 0
	}

	public int get_VisibleLootCount() { }

}

