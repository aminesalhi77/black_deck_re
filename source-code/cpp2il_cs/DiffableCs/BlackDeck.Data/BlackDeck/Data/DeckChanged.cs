namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
public class DeckChanged : IDeckChanged
{
	[CompilerGenerated]
	private string <DeckID>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private bool <IsActive>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private DeckCardEquipUnEquip <State>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private string <CardId>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private string <PrevDeckPower>k__BackingField; //Field offset: 0x28

	public override string CardId
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public override string DeckID
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public override bool IsActive
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public override string PrevDeckPower
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public override DeckCardEquipUnEquip State
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public DeckChanged() { }

	[CompilerGenerated]
	public override string get_CardId() { }

	[CompilerGenerated]
	public override string get_DeckID() { }

	[CompilerGenerated]
	public override bool get_IsActive() { }

	[CompilerGenerated]
	public override string get_PrevDeckPower() { }

	[CompilerGenerated]
	public override DeckCardEquipUnEquip get_State() { }

	[CompilerGenerated]
	public override void set_CardId(string value) { }

	[CompilerGenerated]
	public override void set_DeckID(string value) { }

	[CompilerGenerated]
	public void set_IsActive(bool value) { }

	[CompilerGenerated]
	public override void set_PrevDeckPower(string value) { }

	[CompilerGenerated]
	public override void set_State(DeckCardEquipUnEquip value) { }

}

