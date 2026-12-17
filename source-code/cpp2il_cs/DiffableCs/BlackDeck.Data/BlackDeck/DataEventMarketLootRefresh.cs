namespace BlackDeck;

public class DataEventMarketLootRefresh : IDataEventMarketLootRefresh, IDataEventBase, IEventBase
{
	[CompilerGenerated]
	private bool <IsBuy>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private int <TimeToFree>k__BackingField; //Field offset: 0x14

	public override bool IsBuy
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public override int TimeToFree
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public DataEventMarketLootRefresh() { }

	[CompilerGenerated]
	public override bool get_IsBuy() { }

	[CompilerGenerated]
	public override int get_TimeToFree() { }

	[CompilerGenerated]
	public void set_IsBuy(bool value) { }

	[CompilerGenerated]
	public void set_TimeToFree(int value) { }

}

