using System.Collections.Generic;

namespace BlackDeck.Data;

public class DataEventSummonLiveOpsChanged : IDataEventSummonLiveOpsChanged, IDataEventBase, IEventBase
{
	public List<ISummonLiveOpsAnalytics> Analytics { get; }

	public DataEventSummonLiveOpsChanged(List<ISummonLiveOpsAnalytics> analytics)
	{
	}
}
