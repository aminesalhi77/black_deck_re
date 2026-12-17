namespace BlackDeck;

[NullableContext(1)]
public interface IConfigGuildWarMapLocation
{

	public int CaptureBonus
	{
		 get { } //Length: 0
	}

	public int DefenseSlots
	{
		 get { } //Length: 0
	}

	public bool IsGods
	{
		 get { } //Length: 0
	}

	public GuildWarPosition Position
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IReadOnlyList`1<GuildWarPosition>> Prerequisites
	{
		 get { } //Length: 0
	}

	public int get_CaptureBonus() { }

	public int get_DefenseSlots() { }

	public bool get_IsGods() { }

	public GuildWarPosition get_Position() { }

	public IReadOnlyList<IReadOnlyList`1<GuildWarPosition>> get_Prerequisites() { }

}

