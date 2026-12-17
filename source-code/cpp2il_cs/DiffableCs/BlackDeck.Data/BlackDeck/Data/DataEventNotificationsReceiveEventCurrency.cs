namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
public class DataEventNotificationsReceiveEventCurrency : IDataEventNotificationsReceiveEventCurrency, IDataEventBase, IEventBase
{
	[CompilerGenerated]
	private readonly string <EventId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly IReadOnlyList<IDataModelItem> <Items>k__BackingField; //Field offset: 0x18

	public override string EventId
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override IReadOnlyList<IDataModelItem> Items
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public DataEventNotificationsReceiveEventCurrency(string eventId, IReadOnlyList<IDataModelItem> items) { }

	[CompilerGenerated]
	public override string get_EventId() { }

	[CompilerGenerated]
	public override IReadOnlyList<IDataModelItem> get_Items() { }

}

