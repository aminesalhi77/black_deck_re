namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
public class DataEventLiveOpsLootClaim : IDataEventLiveOpsLootClaim, IDataEventBase, IEventBase
{
	[CompilerGenerated]
	private readonly IReadOnlyList<IDataModelItem> <Loot>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <EventId>k__BackingField; //Field offset: 0x18

	public override string EventId
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override IReadOnlyList<IDataModelItem> Loot
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public DataEventLiveOpsLootClaim(IReadOnlyList<IDataModelItem> loot, string eventId) { }

	[CompilerGenerated]
	public override string get_EventId() { }

	[CompilerGenerated]
	public override IReadOnlyList<IDataModelItem> get_Loot() { }

}

