namespace BlackDeck.Data;

public class DataEventDeckChanged : IDataEventDeckChanged, IDataEventBase, IEventBase
{
	[CompilerGenerated]
	[Nullable(1)]
	private readonly string <ChangedDeckId>k__BackingField; //Field offset: 0x10

	[Nullable(1)]
	public override string ChangedDeckId
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 8
	}

	[NullableContext(1)]
	public DataEventDeckChanged(string changedDeck) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override string get_ChangedDeckId() { }

}

