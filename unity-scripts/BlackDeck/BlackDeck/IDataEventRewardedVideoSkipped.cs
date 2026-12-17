namespace BlackDeck;

public interface IDataEventRewardedVideoSkipped : IDataEventBase, IEventBase
{
	SourceData Source { get; }
}
