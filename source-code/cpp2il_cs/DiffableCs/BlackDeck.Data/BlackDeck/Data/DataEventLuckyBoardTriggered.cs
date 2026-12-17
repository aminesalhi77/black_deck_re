namespace BlackDeck.Data;

public class DataEventLuckyBoardTriggered : IDataEventLuckyBoardTriggered, IDataEventBase, IEventBase
{
	[CompilerGenerated]
	[Nullable(1)]
	private readonly string <PackId>k__BackingField; //Field offset: 0x10

	[Nullable(1)]
	public override string PackId
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 8
	}

	[NullableContext(1)]
	public DataEventLuckyBoardTriggered(string packId) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override string get_PackId() { }

}

