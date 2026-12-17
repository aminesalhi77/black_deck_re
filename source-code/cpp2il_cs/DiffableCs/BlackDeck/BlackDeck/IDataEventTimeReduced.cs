namespace BlackDeck;

public interface IDataEventTimeReduced : IDataEventBase, IEventBase
{

	public int LeftTimeAfterReduce
	{
		 get { } //Length: 0
	}

	[Nullable(1)]
	public string Placement
	{
		[NullableContext(1)]
		 get { } //Length: 0
	}

	public int ReduceTime
	{
		 get { } //Length: 0
	}

	public SourceData Source
	{
		 get { } //Length: 0
	}

	public int get_LeftTimeAfterReduce() { }

	[NullableContext(1)]
	public string get_Placement() { }

	public int get_ReduceTime() { }

	public SourceData get_Source() { }

}

