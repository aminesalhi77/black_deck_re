namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public sealed class DataEventCardAscension : IDataEventCardAscension, IDataEventBase, IEventBase
{
	[CompilerGenerated]
	private readonly string <CardId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly IDeckCard <OldCard>k__BackingField; //Field offset: 0x18

	public override string CardId
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override IDeckCard OldCard
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public DataEventCardAscension(string cardId, IDeckCard oldCard) { }

	[CompilerGenerated]
	public override string get_CardId() { }

	[CompilerGenerated]
	public override IDeckCard get_OldCard() { }

}

