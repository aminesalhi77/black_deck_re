namespace BlackDeck;

[NullableContext(1)]
public interface IDataModelTowerLoot
{

	public IReadOnlyList<IDataModelItem> GetCheckPointReward
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDataModelItem> GetChestFinalReward
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDataModelItem> GetChestReward
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDataModelItem> GetGoldReward
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDataModelItem> get_GetCheckPointReward() { }

	public IReadOnlyList<IDataModelItem> get_GetChestFinalReward() { }

	public IReadOnlyList<IDataModelItem> get_GetChestReward() { }

	public IReadOnlyList<IDataModelItem> get_GetGoldReward() { }

}

