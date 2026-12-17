namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
public class LoreViewRewardConfig : ILoreViewRewardConfig
{
	[SerializeField]
	internal int rank; //Field offset: 0x10
	[SerializeField]
	internal List<DataLootConfig> loot; //Field offset: 0x18

	private override IReadOnlyList<IDataLootConfig> BlackDeck.ILoreViewRewardConfig.Loot
	{
		private get { } //Length: 8
	}

	private override int BlackDeck.ILoreViewRewardConfig.Rank
	{
		private get { } //Length: 8
	}

	public LoreViewRewardConfig() { }

	private override IReadOnlyList<IDataLootConfig> BlackDeck.ILoreViewRewardConfig.get_Loot() { }

	private override int BlackDeck.ILoreViewRewardConfig.get_Rank() { }

}

