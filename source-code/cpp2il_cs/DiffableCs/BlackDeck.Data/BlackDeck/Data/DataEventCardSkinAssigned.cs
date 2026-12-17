namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
public sealed class DataEventCardSkinAssigned : IDataEventCardSkinAssigned, IDataEventBase, IEventBase
{
	[CompilerGenerated]
	private readonly string <SkinId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <CardId>k__BackingField; //Field offset: 0x18

	public override string CardId
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override string SkinId
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public DataEventCardSkinAssigned(string skinId, string cardId) { }

	[CompilerGenerated]
	public override string get_CardId() { }

	[CompilerGenerated]
	public override string get_SkinId() { }

}

