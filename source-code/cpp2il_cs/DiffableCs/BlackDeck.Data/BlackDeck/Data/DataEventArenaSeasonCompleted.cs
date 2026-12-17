namespace BlackDeck.Data;

public class DataEventArenaSeasonCompleted : IDataEventArenaSeasonCompleted, IDataEventBase, IEventBase
{
	[CompilerGenerated]
	private Leagues <OldLeague>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Leagues <NewLeague>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private int <OldCups>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private int <NewCups>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private bool <IsChest>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private bool <RefreshEnemies>k__BackingField; //Field offset: 0x21
	[CompilerGenerated]
	[Nullable(1)]
	private string <LeagueSeasonChestId>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private int <Position>k__BackingField; //Field offset: 0x30

	public override bool IsChest
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	[Nullable(1)]
	public override string LeagueSeasonChestId
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 8
		[CompilerGenerated]
		[NullableContext(1)]
		 set { } //Length: 8
	}

	public override int NewCups
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public override Leagues NewLeague
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public override int OldCups
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public override Leagues OldLeague
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public override int Position
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public override bool RefreshEnemies
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public DataEventArenaSeasonCompleted() { }

	[CompilerGenerated]
	public override bool get_IsChest() { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override string get_LeagueSeasonChestId() { }

	[CompilerGenerated]
	public override int get_NewCups() { }

	[CompilerGenerated]
	public override Leagues get_NewLeague() { }

	[CompilerGenerated]
	public override int get_OldCups() { }

	[CompilerGenerated]
	public override Leagues get_OldLeague() { }

	[CompilerGenerated]
	public override int get_Position() { }

	[CompilerGenerated]
	public override bool get_RefreshEnemies() { }

	[CompilerGenerated]
	public void set_IsChest(bool value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public void set_LeagueSeasonChestId(string value) { }

	[CompilerGenerated]
	public void set_NewCups(int value) { }

	[CompilerGenerated]
	public void set_NewLeague(Leagues value) { }

	[CompilerGenerated]
	public void set_OldCups(int value) { }

	[CompilerGenerated]
	public void set_OldLeague(Leagues value) { }

	[CompilerGenerated]
	public void set_Position(int value) { }

	[CompilerGenerated]
	public void set_RefreshEnemies(bool value) { }

}

