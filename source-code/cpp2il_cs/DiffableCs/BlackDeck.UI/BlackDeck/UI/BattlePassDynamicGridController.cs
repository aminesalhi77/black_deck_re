namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class BattlePassDynamicGridController
{
	[CompilerGenerated]
	private readonly List<IDataModelMission> <Rewards>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly int <Level>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly int <NextReward>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private readonly IFeatureBattlePass <FeatureBattlePass>k__BackingField; //Field offset: 0x20

	public IFeatureBattlePass FeatureBattlePass
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public int Level
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public int NextReward
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public List<IDataModelMission> Rewards
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public BattlePassDynamicGridController(List<IDataModelMission> rewards, int level, int nextReward, IFeatureBattlePass featureBattlePass) { }

	[CompilerGenerated]
	public IFeatureBattlePass get_FeatureBattlePass() { }

	[CompilerGenerated]
	public int get_Level() { }

	[CompilerGenerated]
	public int get_NextReward() { }

	[CompilerGenerated]
	public List<IDataModelMission> get_Rewards() { }

}

