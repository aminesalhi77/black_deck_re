namespace BlackDeck.Data;

public class DataEventArenaGuildArenaPlayerLeave : IDataEventArenaGuildArenaPlayerLeave, IDataEventBase, IEventBase
{
	[CompilerGenerated]
	[Nullable(1)]
	private readonly string <PlayerId>k__BackingField; //Field offset: 0x10

	[Nullable(1)]
	public override string PlayerId
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 8
	}

	[NullableContext(1)]
	public DataEventArenaGuildArenaPlayerLeave(string playerId) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override string get_PlayerId() { }

}

