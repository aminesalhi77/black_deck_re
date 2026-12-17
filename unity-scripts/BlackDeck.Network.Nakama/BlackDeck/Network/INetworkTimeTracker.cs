using System;

namespace BlackDeck.Network;

public interface INetworkTimeTracker
{
	void TrackTime(string scheme, string step, DateTime startTime, string status);
}
