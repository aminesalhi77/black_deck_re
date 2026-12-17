namespace BlackDeck;

[NullableContext(1)]
public interface IDataModelAdRewards
{

	public int Counter
	{
		 get { } //Length: 0
	}

	public IReadOnlyDictionary<String, IDataModelAdRewardsPlaceCategory> Places
	{
		 get { } //Length: 0
	}

	public IReadOnlyDictionary<String, Int32> RewardCategories
	{
		 get { } //Length: 0
	}

	public int TowerCounter
	{
		 get { } //Length: 0
	}

	public int get_Counter() { }

	public IReadOnlyDictionary<String, IDataModelAdRewardsPlaceCategory> get_Places() { }

	public IReadOnlyDictionary<String, Int32> get_RewardCategories() { }

	public int get_TowerCounter() { }

}

