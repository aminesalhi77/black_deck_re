namespace BlackDeck.Data;

public sealed class DataEventTimeReduced : IDataEventTimeReduced, IDataEventBase, IEventBase
{
	public int ReduceTime { get; }

	public int LeftTimeAfterReduce { get; }

	public string Placement { get; }

	public SourceData Source { get; }

	public DataEventTimeReduced(int reduceTime, int leftTimeAdterReduce, string placement, SourceData source)
	{
	}
}
