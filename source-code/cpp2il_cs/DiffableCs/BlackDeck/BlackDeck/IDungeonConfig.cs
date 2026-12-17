namespace BlackDeck;

[NullableContext(1)]
public interface IDungeonConfig
{

	public string Description
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDataLootStage> DungeonParams
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDungeonDurationCycle> DurationCycles
	{
		 get { } //Length: 0
	}

	public string Icon
	{
		 get { } //Length: 0
	}

	public string Id
	{
		 get { } //Length: 0
	}

	public string Image
	{
		 get { } //Length: 0
	}

	public int InitialUnlock
	{
		 get { } //Length: 0
	}

	public string Name
	{
		 get { } //Length: 0
	}

	public int RankUnlock
	{
		 get { } //Length: 0
	}

	public int UnlockGems
	{
		 get { } //Length: 0
	}

	public int UnlockPeriod
	{
		 get { } //Length: 0
	}

	public string get_Description() { }

	public IReadOnlyList<IDataLootStage> get_DungeonParams() { }

	public IReadOnlyList<IDungeonDurationCycle> get_DurationCycles() { }

	public string get_Icon() { }

	public string get_Id() { }

	public string get_Image() { }

	public int get_InitialUnlock() { }

	public string get_Name() { }

	public int get_RankUnlock() { }

	public int get_UnlockGems() { }

	public int get_UnlockPeriod() { }

}

