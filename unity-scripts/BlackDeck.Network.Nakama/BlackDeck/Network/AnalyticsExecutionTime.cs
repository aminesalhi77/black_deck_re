namespace BlackDeck.Network;

public struct AnalyticsExecutionTime(string scheme, string step, float time, string status)
{
	public string scheme = null;

	public string step = null;

	public float time = 0f;

	public string status = null;
}
