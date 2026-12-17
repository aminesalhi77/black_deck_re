namespace BlackDeck;

public interface IActivityRewardConfig
{
	int Minutes { get; }

	IDataLootConfig Reward { get; }
}
