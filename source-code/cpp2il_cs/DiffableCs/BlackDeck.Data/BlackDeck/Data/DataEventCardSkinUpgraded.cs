namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
public sealed class DataEventCardSkinUpgraded : IDataEventCardSkinUpgraded, IDataEventBase, IEventBase
{
	[CompilerGenerated]
	private readonly string <SkinId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <Source>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly string <CardId>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<ResourceType, Int32> <Price>k__BackingField; //Field offset: 0x28

	public override string CardId
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override IReadOnlyDictionary<ResourceType, Int32> Price
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override string SkinId
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override string Source
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public DataEventCardSkinUpgraded(string skinId, string source, string cardId, IReadOnlyDictionary<ResourceType, Int32> price) { }

	[CompilerGenerated]
	public override string get_CardId() { }

	[CompilerGenerated]
	public override IReadOnlyDictionary<ResourceType, Int32> get_Price() { }

	[CompilerGenerated]
	public override string get_SkinId() { }

	[CompilerGenerated]
	public override string get_Source() { }

}

