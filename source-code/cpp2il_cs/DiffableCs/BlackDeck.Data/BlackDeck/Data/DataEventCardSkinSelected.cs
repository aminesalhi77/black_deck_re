namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
public sealed class DataEventCardSkinSelected : IDataEventCardSkinSelected, IDataEventBase, IEventBase
{
	[CompilerGenerated]
	private readonly string <CardId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <SkinIdBefore>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly string <SkinIdAfter>k__BackingField; //Field offset: 0x20

	public override string CardId
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override string SkinIdAfter
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override string SkinIdBefore
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public DataEventCardSkinSelected(string cardId, string skinIdBefore, string skinIdAfter) { }

	[CompilerGenerated]
	public override string get_CardId() { }

	[CompilerGenerated]
	public override string get_SkinIdAfter() { }

	[CompilerGenerated]
	public override string get_SkinIdBefore() { }

}

