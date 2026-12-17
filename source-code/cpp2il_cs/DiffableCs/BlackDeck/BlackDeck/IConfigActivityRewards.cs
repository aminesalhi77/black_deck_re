namespace BlackDeck;

[NullableContext(1)]
public interface IConfigActivityRewards
{

	public IReadOnlyList<IActivityRewardConfig> Rewards
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IActivityRewardConfig> get_Rewards() { }

}

