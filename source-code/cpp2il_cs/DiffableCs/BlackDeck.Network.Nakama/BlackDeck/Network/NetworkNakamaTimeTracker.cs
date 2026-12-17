namespace BlackDeck.Network;

[Nullable(0)]
[NullableContext(1)]
public class NetworkNakamaTimeTracker : INetworkTimeTracker
{
	private readonly List<AnalyticsExecutionTime> analytics; //Field offset: 0x10

	[PublicAPI]
	public IReadOnlyList<AnalyticsExecutionTime> Analytics
	{
		 get { } //Length: 8
	}

	public NetworkNakamaTimeTracker() { }

	[PublicAPI]
	public void AnalyticsClear() { }

	public IReadOnlyList<AnalyticsExecutionTime> get_Analytics() { }

	public override void TrackTime(string scheme, string step, DateTime startTime, string status) { }

}

