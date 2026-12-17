namespace BlackDeck;

[NullableContext(1)]
public interface IDataModelRewardDaily
{

	public int Day
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDataModelItem> Rewards
	{
		 get { } //Length: 0
	}

	public int get_Day() { }

	public IReadOnlyList<IDataModelItem> get_Rewards() { }

}

