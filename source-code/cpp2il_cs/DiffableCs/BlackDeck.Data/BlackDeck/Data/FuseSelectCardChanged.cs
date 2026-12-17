namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
public sealed class FuseSelectCardChanged : IFuseSelectCardChanged, IDataEventBase, IEventBase
{
	[CompilerGenerated]
	private readonly string <FuseId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly int <SlotIndex>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly string <FullCardId>k__BackingField; //Field offset: 0x20

	public override string FullCardId
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override string FuseId
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override int SlotIndex
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public FuseSelectCardChanged(string fuseId, int slotIndex, string fullCardId) { }

	[CompilerGenerated]
	public override string get_FullCardId() { }

	[CompilerGenerated]
	public override string get_FuseId() { }

	[CompilerGenerated]
	public override int get_SlotIndex() { }

}

