namespace BlackDeck.Data;

public class SummonLiveOpsAnalytics : ISummonLiveOpsAnalytics
{
	public string Id { get; set; }

	public int Value { get; set; }

	public bool IsClaim { get; set; }
}
