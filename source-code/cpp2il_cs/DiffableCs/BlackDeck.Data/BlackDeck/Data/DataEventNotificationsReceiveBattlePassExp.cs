namespace BlackDeck.Data;

public class DataEventNotificationsReceiveBattlePassExp : IDataEventNotificationsReceiveBattlePassExp, IDataEventBase, IEventBase
{
	[CompilerGenerated]
	[Nullable(1)]
	private readonly string <EventId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly int <EventScore>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly SourceData <Source>k__BackingField; //Field offset: 0x20

	[Nullable(1)]
	public override string EventId
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 8
	}

	public override int EventScore
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override SourceData Source
	{
		[CompilerGenerated]
		 get { } //Length: 12
	}

	[NullableContext(1)]
	public DataEventNotificationsReceiveBattlePassExp(string eventId, int eventScore, SourceData source) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override string get_EventId() { }

	[CompilerGenerated]
	public override int get_EventScore() { }

	[CompilerGenerated]
	public override SourceData get_Source() { }

}

