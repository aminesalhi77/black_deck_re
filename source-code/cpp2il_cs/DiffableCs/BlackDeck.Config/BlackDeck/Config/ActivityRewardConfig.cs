namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
public class ActivityRewardConfig : IActivityRewardConfig
{
	[SerializeField]
	private int minutes; //Field offset: 0x10
	[SerializeField]
	private DataLootConfig loot; //Field offset: 0x18

	private override int BlackDeck.IActivityRewardConfig.Minutes
	{
		private get { } //Length: 8
	}

	private override IDataLootConfig BlackDeck.IActivityRewardConfig.Reward
	{
		private get { } //Length: 8
	}

	public ActivityRewardConfig(int minutes, DataLootConfig loot) { }

	private override int BlackDeck.IActivityRewardConfig.get_Minutes() { }

	private override IDataLootConfig BlackDeck.IActivityRewardConfig.get_Reward() { }

}

