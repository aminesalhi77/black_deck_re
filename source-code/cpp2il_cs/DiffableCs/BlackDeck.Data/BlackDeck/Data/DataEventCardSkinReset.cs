namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
public sealed class DataEventCardSkinReset : IDataEventCardSkinReset, IDataEventBase, IEventBase, IHasSourceData
{
	[CompilerGenerated]
	private readonly IDataModelCard <Card>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <SkinId>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly SourceData <Source>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly int <Level>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly bool <IsSelected>k__BackingField; //Field offset: 0x34
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<ResourceType, Int32> <AddResources>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[Nullable(2)]
	private readonly IReadOnlyDictionary<ResourceType, Int32> <RemoveResources>k__BackingField; //Field offset: 0x40

	public override IReadOnlyDictionary<ResourceType, Int32> AddResources
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override IDataModelCard Card
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override bool IsSelected
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override int Level
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	[Nullable(2)]
	public override IReadOnlyDictionary<ResourceType, Int32> RemoveResources
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
	}

	public override string SkinId
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override SourceData Source
	{
		[CompilerGenerated]
		 get { } //Length: 12
	}

	public DataEventCardSkinReset(IDataModelCard oldCard, string skinId, SourceData source, int level, IReadOnlyDictionary<ResourceType, Int32> addResources, IReadOnlyDictionary<ResourceType, Int32> removeResources, bool isSelected) { }

	public DataEventCardSkinReset(IDataModelCard oldCard, string skinId, SourceData source, int level, IReadOnlyDictionary<ResourceType, Int32> addResources, bool isSelected) { }

	[CompilerGenerated]
	public override IReadOnlyDictionary<ResourceType, Int32> get_AddResources() { }

	[CompilerGenerated]
	public override IDataModelCard get_Card() { }

	[CompilerGenerated]
	public override bool get_IsSelected() { }

	[CompilerGenerated]
	public override int get_Level() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override IReadOnlyDictionary<ResourceType, Int32> get_RemoveResources() { }

	[CompilerGenerated]
	public override string get_SkinId() { }

	[CompilerGenerated]
	public override SourceData get_Source() { }

}

