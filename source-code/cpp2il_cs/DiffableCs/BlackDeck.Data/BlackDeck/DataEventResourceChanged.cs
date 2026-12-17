namespace BlackDeck;

public sealed class DataEventResourceChanged : IDataEventResourceChanged, IDataEventBase, IEventBase
{
	[CompilerGenerated]
	private readonly ResourceType <ResourceType>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly int <Amount>k__BackingField; //Field offset: 0x14

	public override int Amount
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override ResourceType ResourceType
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public DataEventResourceChanged(ResourceType resourceType, int amount) { }

	[CompilerGenerated]
	public override int get_Amount() { }

	[CompilerGenerated]
	public override ResourceType get_ResourceType() { }

}

