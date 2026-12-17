namespace BlackDeck;

public interface IDataEventSummonLiveOpsChanged : IDataEventBase, IEventBase
{

	[Nullable(1)]
	public List<ISummonLiveOpsAnalytics> Analytics
	{
		[NullableContext(1)]
		 get { } //Length: 0
	}

	[NullableContext(1)]
	public List<ISummonLiveOpsAnalytics> get_Analytics() { }

}

