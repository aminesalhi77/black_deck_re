namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
public class DungeonConfig : IDungeonConfig
{
	[SerializeField]
	internal DungeonConfigInfo info; //Field offset: 0x10
	[SerializeField]
	internal List<DataLootStage> dungeonParams; //Field offset: 0x18

	public override string Description
	{
		 get { } //Length: 28
	}

	public override IReadOnlyList<IDataLootStage> DungeonParams
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<IDungeonDurationCycle> DurationCycles
	{
		 get { } //Length: 28
	}

	public override string Icon
	{
		 get { } //Length: 28
	}

	public override string Id
	{
		 get { } //Length: 28
	}

	public override string Image
	{
		 get { } //Length: 28
	}

	public override int InitialUnlock
	{
		 get { } //Length: 28
	}

	public override string Name
	{
		 get { } //Length: 28
	}

	public override int RankUnlock
	{
		 get { } //Length: 28
	}

	public override int UnlockGems
	{
		 get { } //Length: 28
	}

	public override int UnlockPeriod
	{
		 get { } //Length: 28
	}

	public DungeonConfig() { }

	public override string get_Description() { }

	public override IReadOnlyList<IDataLootStage> get_DungeonParams() { }

	public override IReadOnlyList<IDungeonDurationCycle> get_DurationCycles() { }

	public override string get_Icon() { }

	public override string get_Id() { }

	public override string get_Image() { }

	public override int get_InitialUnlock() { }

	public override string get_Name() { }

	public override int get_RankUnlock() { }

	public override int get_UnlockGems() { }

	public override int get_UnlockPeriod() { }

}

