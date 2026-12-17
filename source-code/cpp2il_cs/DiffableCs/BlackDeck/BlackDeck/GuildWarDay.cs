namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class GuildWarDay
{
	[CompilerGenerated]
	private readonly DayOfWeek <DayOfWeek>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <GuildWarId>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly string <EmptyGuildWarId>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly bool <IsWarPossible>k__BackingField; //Field offset: 0x28

	public DayOfWeek DayOfWeek
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public string EmptyGuildWarId
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public string GuildWarId
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool IsWarPossible
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public GuildWarDay(DayOfWeek dayOfWeek, string guildWarId, string emptyGuildWarId, bool isWarPossible) { }

	[CompilerGenerated]
	public DayOfWeek get_DayOfWeek() { }

	[CompilerGenerated]
	public string get_EmptyGuildWarId() { }

	[CompilerGenerated]
	public string get_GuildWarId() { }

	[CompilerGenerated]
	public bool get_IsWarPossible() { }

}

