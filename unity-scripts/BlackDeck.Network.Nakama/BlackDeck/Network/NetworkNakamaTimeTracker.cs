using System;
using System.Collections.Generic;
using JetBrains.Annotations;

namespace BlackDeck.Network;

public class NetworkNakamaTimeTracker : INetworkTimeTracker
{
	private readonly List<AnalyticsExecutionTime> analytics;

	[PublicAPI]
	public IReadOnlyList<AnalyticsExecutionTime> Analytics => null;

	public void TrackTime(string scheme, string step, DateTime startTime, string status)
	{
	}

	[PublicAPI]
	public void AnalyticsClear()
	{
	}
}
