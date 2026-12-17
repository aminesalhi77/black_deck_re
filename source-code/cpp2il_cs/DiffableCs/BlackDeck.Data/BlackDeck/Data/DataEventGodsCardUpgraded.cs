namespace BlackDeck.Data;

public sealed class DataEventGodsCardUpgraded : IDataEventGodsCardUpgraded, IDataEventBase, IEventBase
{
	[CompilerGenerated]
	[Nullable(1)]
	private readonly string <CardId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly GodsCardUpdateType <GodsCardUpdateType>k__BackingField; //Field offset: 0x18

	[Nullable(1)]
	public override string CardId
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 8
	}

	public override GodsCardUpdateType GodsCardUpdateType
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	[NullableContext(1)]
	public DataEventGodsCardUpgraded(GodsCardUpdateType godsCardUpdateType, string cardId) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override string get_CardId() { }

	[CompilerGenerated]
	public override GodsCardUpdateType get_GodsCardUpdateType() { }

}

