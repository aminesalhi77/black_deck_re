namespace BlackDeck;

public interface IDataEventTimeReduced : IDataEventBase, IEventBase
{
	int ReduceTime { get; }

	int LeftTimeAfterReduce { get; }

	string Placement { get; }

	SourceData Source { get; }
}
