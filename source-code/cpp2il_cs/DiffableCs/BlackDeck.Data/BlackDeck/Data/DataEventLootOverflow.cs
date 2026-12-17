namespace BlackDeck.Data;

public class DataEventLootOverflow : IDataEventLootOverflow, IDataEventBase, IEventBase
{
	[CompilerGenerated]
	private bool <IsCards>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private bool <IsEquipments>k__BackingField; //Field offset: 0x11

	public override bool IsCards
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public override bool IsEquipments
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public DataEventLootOverflow() { }

	[CompilerGenerated]
	public override bool get_IsCards() { }

	[CompilerGenerated]
	public override bool get_IsEquipments() { }

	[CompilerGenerated]
	public void set_IsCards(bool value) { }

	[CompilerGenerated]
	public void set_IsEquipments(bool value) { }

}

