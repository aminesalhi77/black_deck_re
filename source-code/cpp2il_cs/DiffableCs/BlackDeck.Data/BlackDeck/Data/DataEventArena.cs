namespace BlackDeck.Data;

public sealed class DataEventArena : IDataEventArena, IDataEventBase, IEventBase
{
	[CompilerGenerated]
	private Leagues <OldLeague>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Leagues <NewLeague>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private Leagues <LeagueDown>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private bool <UpdateUI>k__BackingField; //Field offset: 0x1C

	public override Leagues LeagueDown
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

	public override Leagues OldLeague
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public override bool UpdateUI
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public DataEventArena() { }

	[CompilerGenerated]
	public override Leagues get_LeagueDown() { }

	[CompilerGenerated]
	public override Leagues get_NewLeague() { }

	[CompilerGenerated]
	public override Leagues get_OldLeague() { }

	[CompilerGenerated]
	public override bool get_UpdateUI() { }

	[CompilerGenerated]
	public void set_LeagueDown(Leagues value) { }

	[CompilerGenerated]
	public void set_NewLeague(Leagues value) { }

	[CompilerGenerated]
	public void set_OldLeague(Leagues value) { }

	[CompilerGenerated]
	public void set_UpdateUI(bool value) { }

}

