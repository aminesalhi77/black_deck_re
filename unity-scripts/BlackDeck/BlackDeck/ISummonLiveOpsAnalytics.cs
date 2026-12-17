namespace BlackDeck;

public interface ISummonLiveOpsAnalytics
{
	string Id { get; set; }

	int Value { get; set; }

	bool IsClaim { get; set; }
}
