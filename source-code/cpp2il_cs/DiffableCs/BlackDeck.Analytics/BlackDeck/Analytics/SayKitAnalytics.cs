namespace BlackDeck.Analytics;

[Nullable(0)]
[NullableContext(1)]
public class SayKitAnalytics : IAnalyticService
{

	public override int ArenaCount
	{
		 get { } //Length: 488
	}

	public override bool Initialized
	{
		 get { } //Length: 8
	}

	public SayKitAnalytics() { }

	public override void ArenaComplete() { }

	public override void ArenaFailed() { }

	public override void ArenaStart() { }

	public override void Click(string click) { }

	public override void CompanyComplete(int stage) { }

	public override void CompanyFailed(int stage) { }

	public override void CompanyStart(int stage) { }

	public override void EventComplete(int number) { }

	public override void EventFailed(int number) { }

	public override void EventStart(int number) { }

	public override int get_ArenaCount() { }

	public override bool get_Initialized() { }

	private void LevelComplete(string tag, int level) { }

	private void LevelFailed(string tag, int level) { }

	private void LevelStart(string tag, int level) { }

	public override void LogStartResources(int gems, int coins) { }

	private void OverrideLevel() { }

	public override void SetOverrideAnalytics(int abTestsVersion) { }

	public override void SetPlayerId(string playerId) { }

	public override void TowerComplete(int startFloor) { }

	public override void TowerFailed(int startFloor) { }

	public override void TowerStart(int startFloor) { }

	public override void TrackApplicationLoaded() { }

	public override void TrackCustomEvent(string key, int param1, int param2, Dictionary<String, Object> extra, Dictionary<String, Object> extra2, string tag) { }

	public override void TrackCustomEvent(string key, int param1, int param2, int param3, Dictionary<String, Object> extra, Dictionary<String, Object> extra2, string tag) { }

	public override void TrackCustomEvent(string key, Dictionary<String, Object> eventData) { }

	public override void TrackCustomEvent(string key, string id, Dictionary<String, Object> eventData) { }

	public override void TrackCustomEvent0(string key, int param1, int param2, int param3, string extra, Dictionary<String, Object> extra2, string tag) { }

	public override void TrackCustomEventSimple(string key, int param1, int param2, string extra, string extra2, string tag) { }

	public override void TrackErrorEvent(string name, string condition, string message) { }

	public override void TrackErrorEvent(string name, string message) { }

	public override void TrackEvent(string eventId, string stringParam1, string stringParam2) { }

	public override void TrackHardIncome(int amount, int total, string place) { }

	public override void TrackHardOutcome(int amount, int total, string place) { }

	public override void TrackInterstitialOffer(string place, string extra = "") { }

	public override void TrackRewardedOffer(string place, string extra = "") { }

	public override void TrackSoftIncome(int amount, int total, string place) { }

	public override void TrackSoftOutcome(int amount, int total, string place) { }

}

