namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
internal class GameTime : IGameTime
{
	private readonly IDataPlayer _playerData; //Field offset: 0x10
	[CompilerGenerated]
	private readonly DateTime <Now>k__BackingField; //Field offset: 0x18

	public override DateTime Now
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public GameTime(IDataPlayer playerData, DateTime dateTime) { }

	public override DateTime Add(TimeSpan fromDays) { }

	[CompilerGenerated]
	public override DateTime get_Now() { }

	private TimeSpan GetServerCheatTimeShift(IDataPlayer player) { }

	public override DateTime GetServerTime(TimeSpan withShift) { }

	public override DateTime GetServerTime(IDataPlayer player) { }

	public override DateTime GetUtcTime(IDataPlayer player) { }

	private static DateTime SafeAdd(DateTime baseTime, TimeSpan delta) { }

}

