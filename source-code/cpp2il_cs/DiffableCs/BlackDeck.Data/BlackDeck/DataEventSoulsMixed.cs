namespace BlackDeck;

public sealed class DataEventSoulsMixed : IDataEventSoulsMixed, IDataEventBase, IEventBase
{
	[CompilerGenerated]
	private readonly ResourceType <TargetSoul>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly int <Amount>k__BackingField; //Field offset: 0x14

	public override int Amount
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override ResourceType TargetSoul
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public DataEventSoulsMixed(ResourceType targetSoul, int amount) { }

	[CompilerGenerated]
	public override int get_Amount() { }

	[CompilerGenerated]
	public override ResourceType get_TargetSoul() { }

}

