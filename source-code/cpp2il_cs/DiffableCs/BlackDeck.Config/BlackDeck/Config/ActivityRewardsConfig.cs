namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "ActivityRewardsConfig", menuName = "ScriptableObject/ActivityRewardsConfig")]
internal class ActivityRewardsConfig : BaseConfig, IConfigActivityRewards, IAutoConfigurable
{
	[Header("Daily rewards")]
	[Nullable(1)]
	[SerializeField]
	private List<ActivityRewardConfig> rewards; //Field offset: 0x18

	[Nullable(1)]
	public override IReadOnlyList<IActivityRewardConfig> Rewards
	{
		[NullableContext(1)]
		 get { } //Length: 8
	}

	public ActivityRewardsConfig() { }

	[NullableContext(1)]
	public override IReadOnlyList<IActivityRewardConfig> get_Rewards() { }

	public override void UpdateConfig(bool strict) { }

}

