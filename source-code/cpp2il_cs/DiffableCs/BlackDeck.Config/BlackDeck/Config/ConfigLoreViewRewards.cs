namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "LoreViewRewardsConfig", menuName = "ScriptableObject/LoreViewRewardsConfig")]
public class ConfigLoreViewRewards : BaseConfig, IConfigLoreViewRewards, IAutoConfigurable
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_0
	{
		public int rank; //Field offset: 0x10

		public <>c__DisplayClass1_0() { }

		internal bool <GetRewardAtRank>b__0(LoreViewRewardConfig r) { }

	}

	[Nullable(1)]
	[SerializeField]
	private List<LoreViewRewardConfig> loots; //Field offset: 0x18

	public ConfigLoreViewRewards() { }

	[NullableContext(1)]
	public override ILoreViewRewardConfig GetRewardAtRank(int rank) { }

	public override void UpdateConfig(bool strict) { }

}

