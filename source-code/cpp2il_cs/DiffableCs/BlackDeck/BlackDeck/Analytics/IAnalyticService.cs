namespace BlackDeck.Analytics;

[NullableContext(1)]
public interface IAnalyticService
{

	public int ArenaCount
	{
		 get { } //Length: 0
	}

	public bool Initialized
	{
		 get { } //Length: 0
	}

	public void ArenaComplete() { }

	public void ArenaFailed() { }

	public void ArenaStart() { }

	public void Click(string click) { }

	public void CompanyComplete(int stage) { }

	public void CompanyFailed(int stage) { }

	public void CompanyStart(int stage) { }

	public void EventComplete(int number) { }

	public void EventFailed(int number) { }

	public void EventStart(int number) { }

	public int get_ArenaCount() { }

	public bool get_Initialized() { }

	public void LogStartResources(int gems, int coins) { }

	public void SetOverrideAnalytics(int ABTestsVersion) { }

	public void SetPlayerId(string playerId) { }

	public void TowerComplete(int startFloor) { }

	public void TowerFailed(int startFloor) { }

	public void TowerStart(int startFloor) { }

	public void TrackApplicationLoaded() { }

	public void TrackCustomEvent(string key, int param1, int param2, int param3, Dictionary<String, Object> extra, Dictionary<String, Object> extra2, string tag) { }

	public void TrackCustomEvent(string key, int param1, int param2, Dictionary<String, Object> extra, Dictionary<String, Object> extra2, string tag) { }

	public void TrackCustomEvent(string key, Dictionary<String, Object> eventData) { }

	public void TrackCustomEvent(string key, string id, Dictionary<String, Object> eventData) { }

	public void TrackCustomEvent0(string key, int param1, int param2, int param3, string extra, Dictionary<String, Object> extra2, string tag) { }

	public void TrackCustomEventSimple(string key, int param1, int param2, string extra, string extra2, string tag) { }

	public void TrackErrorEvent(string name, string condition, string message) { }

	public void TrackErrorEvent(string name, string message) { }

	public void TrackEvent(string eventId, string stringParam1, string stringParam2) { }

	public void TrackHardIncome(int amount, int total, string place) { }

	public void TrackHardOutcome(int amount, int total, string place) { }

	public void TrackInterstitialOffer(string place, string extra = "") { }

	public void TrackRewardedOffer(string place, string extra = "") { }

	public void TrackSoftIncome(int amount, int total, string place) { }

	public void TrackSoftOutcome(int amount, int total, string place) { }

}

