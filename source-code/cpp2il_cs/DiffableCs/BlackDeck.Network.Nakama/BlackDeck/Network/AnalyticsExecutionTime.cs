namespace BlackDeck.Network;

[Nullable(0)]
[NullableContext(1)]
public struct AnalyticsExecutionTime
{
	public string scheme; //Field offset: 0x0
	public string step; //Field offset: 0x8
	public float time; //Field offset: 0x10
	public string status; //Field offset: 0x18

	public AnalyticsExecutionTime(string scheme, string step, float time, string status) { }

}

