namespace BlackDeck.Data;

public class DataEventMoneyBoxChanged : IDataEventMoneyBoxChanged, IDataEventBase, IEventBase
{
	[CompilerGenerated]
	private readonly int <Increment>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly bool <IsMoneyBoxOfferReady>k__BackingField; //Field offset: 0x14

	public override int Increment
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override bool IsMoneyBoxOfferReady
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public DataEventMoneyBoxChanged(int increment, bool isMoneyBoxOfferReady) { }

	[CompilerGenerated]
	public override int get_Increment() { }

	[CompilerGenerated]
	public override bool get_IsMoneyBoxOfferReady() { }

}

