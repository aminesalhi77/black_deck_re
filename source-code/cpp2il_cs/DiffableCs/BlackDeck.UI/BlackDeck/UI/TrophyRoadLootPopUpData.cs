namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class TrophyRoadLootPopUpData : BaseLootPopUpData
{
	[CompilerGenerated]
	private readonly IConfigLiveOpsEvent <EventConfig>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly int <LevelLock>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly int <LevelsCount>k__BackingField; //Field offset: 0x2C

	public IConfigLiveOpsEvent EventConfig
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public int LevelLock
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public int LevelsCount
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public TrophyRoadLootPopUpData(IConfigLiveOpsEvent eventConfig, IDataModelItem rewardData, int levelLock, int levelsCount) { }

	[CompilerGenerated]
	public IConfigLiveOpsEvent get_EventConfig() { }

	[CompilerGenerated]
	public int get_LevelLock() { }

	[CompilerGenerated]
	public int get_LevelsCount() { }

}

