namespace BlackDeck.Data;

public sealed class DataEventGodsCardCollected : IDataEventGodsCardCollected, IDataEventBase, IEventBase, IHasSourceData
{
	[CompilerGenerated]
	[Nullable(1)]
	private readonly string <CardName>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly SourceData <Source>k__BackingField; //Field offset: 0x18

	[Nullable(1)]
	public override string CardName
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 8
	}

	public override SourceData Source
	{
		[CompilerGenerated]
		 get { } //Length: 12
	}

	[NullableContext(1)]
	public DataEventGodsCardCollected(string cardName, SourceData source) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override string get_CardName() { }

	[CompilerGenerated]
	public override SourceData get_Source() { }

}

