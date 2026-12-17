namespace BlackDeck.Data;

public sealed class DataEventRewardedVideoSkipped : IDataEventRewardedVideoSkipped, IDataEventBase, IEventBase
{
	public SourceData Source { get; set; }

	public DataEventRewardedVideoSkipped(SourceData source)
	{
	}
}
