namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "DailyRewardsConfig", menuName = "ScriptableObject/DailyRewardsConfig")]
internal class DailyRewardsConfig : BaseConfig, IConfigDailyRewards, IAutoConfigurable
{
	[SerializeField]
	private int lineDays; //Field offset: 0x18
	[SerializeField]
	private int blockDays; //Field offset: 0x1C
	[Nullable(1)]
	[SerializeField]
	private List<DataLoot> rewards; //Field offset: 0x20

	public override int BlockDays
	{
		 get { } //Length: 8
	}

	public override int LineDays
	{
		 get { } //Length: 8
	}

	[Nullable(1)]
	public override IReadOnlyList<IDataLoot> Rewards
	{
		[NullableContext(1)]
		 get { } //Length: 8
	}

	public DailyRewardsConfig() { }

	public override int get_BlockDays() { }

	public override int get_LineDays() { }

	[NullableContext(1)]
	public override IReadOnlyList<IDataLoot> get_Rewards() { }

	public override void UpdateConfig(bool strict) { }

}

