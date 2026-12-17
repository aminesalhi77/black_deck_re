namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
public class DataEventCardConvert : IDataEventCardConvert, IDataEventBase, IEventBase
{
	[CompilerGenerated]
	private readonly IResourceItem <ResourceItem>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly List<ICardBase> <SacrificesCards>k__BackingField; //Field offset: 0x18

	public override IResourceItem ResourceItem
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override List<ICardBase> SacrificesCards
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public DataEventCardConvert(IResourceItem resourceItem, List<ICardBase> sacrificesCards) { }

	[CompilerGenerated]
	public override IResourceItem get_ResourceItem() { }

	[CompilerGenerated]
	public override List<ICardBase> get_SacrificesCards() { }

}

