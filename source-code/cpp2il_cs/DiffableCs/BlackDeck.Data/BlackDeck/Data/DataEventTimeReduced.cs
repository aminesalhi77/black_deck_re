namespace BlackDeck.Data;

public sealed class DataEventTimeReduced : IDataEventTimeReduced, IDataEventBase, IEventBase
{
	[CompilerGenerated]
	private readonly int <ReduceTime>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly int <LeftTimeAfterReduce>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	[Nullable(1)]
	private readonly string <Placement>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly SourceData <Source>k__BackingField; //Field offset: 0x20

	public override int LeftTimeAfterReduce
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	[Nullable(1)]
	public override string Placement
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 8
	}

	public override int ReduceTime
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override SourceData Source
	{
		[CompilerGenerated]
		 get { } //Length: 12
	}

	[NullableContext(1)]
	public DataEventTimeReduced(int reduceTime, int leftTimeAdterReduce, string placement, SourceData source) { }

	[CompilerGenerated]
	public override int get_LeftTimeAfterReduce() { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override string get_Placement() { }

	[CompilerGenerated]
	public override int get_ReduceTime() { }

	[CompilerGenerated]
	public override SourceData get_Source() { }

}

