namespace BlackDeck.Data;

public class DataEventNotificationsReceiveSoftCurrency : IDataEventNotificationsReceiveSoftCurrency, IDataEventBase, IEventBase
{
	[CompilerGenerated]
	[Nullable(1)]
	private readonly string <EventId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly int <EventScore>k__BackingField; //Field offset: 0x18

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

	[NullableContext(1)]
	public DataEventNotificationsReceiveSoftCurrency(string eventId, int eventScore) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override string get_EventId() { }

	[CompilerGenerated]
	public override int get_EventScore() { }

}

