namespace BlackDeck.Data;

public class DataEventLiveOpsScoreChanged : IDataEventLiveOpsScoreChanged, IDataEventBase, IEventBase
{
	[CompilerGenerated]
	[Nullable(1)]
	private readonly string <EventId>k__BackingField; //Field offset: 0x10

	[Nullable(1)]
	public override string EventId
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 8
	}

	[NullableContext(1)]
	public DataEventLiveOpsScoreChanged(string eventId) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override string get_EventId() { }

}

