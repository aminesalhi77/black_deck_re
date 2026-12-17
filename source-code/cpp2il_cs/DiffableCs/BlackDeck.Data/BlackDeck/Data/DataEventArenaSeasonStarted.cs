namespace BlackDeck.Data;

public class DataEventArenaSeasonStarted : IDataEventArenaSeasonStarted, IDataEventBase, IEventBase
{
	[CompilerGenerated]
	private Leagues <League>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private int <Cups>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	[Nullable(1)]
	private string <LeagueSeasonChestId>k__BackingField; //Field offset: 0x18

	public override int Cups
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public override Leagues League
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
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

	public DataEventArenaSeasonStarted() { }

	[CompilerGenerated]
	public override int get_Cups() { }

	[CompilerGenerated]
	public override Leagues get_League() { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override string get_LeagueSeasonChestId() { }

	[CompilerGenerated]
	public void set_Cups(int value) { }

	[CompilerGenerated]
	public void set_League(Leagues value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public void set_LeagueSeasonChestId(string value) { }

}

