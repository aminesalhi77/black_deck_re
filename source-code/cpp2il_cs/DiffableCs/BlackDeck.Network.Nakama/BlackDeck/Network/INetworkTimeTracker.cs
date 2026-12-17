namespace BlackDeck.Network;

[NullableContext(1)]
public interface INetworkTimeTracker
{

	public void TrackTime(string scheme, string step, DateTime startTime, string status) { }

}

