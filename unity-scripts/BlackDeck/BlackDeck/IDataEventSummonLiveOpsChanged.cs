using System.Collections.Generic;

namespace BlackDeck;

public interface IDataEventSummonLiveOpsChanged : IDataEventBase, IEventBase
{
	List<ISummonLiveOpsAnalytics> Analytics { get; }
}
