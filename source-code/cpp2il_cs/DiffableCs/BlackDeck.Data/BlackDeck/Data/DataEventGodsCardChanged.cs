namespace BlackDeck.Data;

public class DataEventGodsCardChanged : IDataEventGodsCardChanged, IDataEventBase, IEventBase
{
	[CompilerGenerated]
	[Nullable(1)]
	private readonly IDataModelCard <Card>k__BackingField; //Field offset: 0x10

	[Nullable(1)]
	public override IDataModelCard Card
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 8
	}

	[NullableContext(1)]
	public DataEventGodsCardChanged(IDataModelCard card) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override IDataModelCard get_Card() { }

}

