namespace BlackDeck.Data;

public sealed class DataEventLetterChanged : IDataEventLetterChanged, IDataEventBase, IEventBase
{
	[CompilerGenerated]
	[Nullable(1)]
	private IDataModelLetter <Letter>k__BackingField; //Field offset: 0x10

	[Nullable(1)]
	public override IDataModelLetter Letter
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 8
		[CompilerGenerated]
		[NullableContext(1)]
		 set { } //Length: 8
	}

	public DataEventLetterChanged() { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override IDataModelLetter get_Letter() { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override void set_Letter(IDataModelLetter value) { }

}

