namespace BlackDeck;

[NullableContext(1)]
public interface IActivityRewardConfig
{

	public int Minutes
	{
		 get { } //Length: 0
	}

	public IDataLootConfig Reward
	{
		 get { } //Length: 0
	}

	public int get_Minutes() { }

	public IDataLootConfig get_Reward() { }

}

