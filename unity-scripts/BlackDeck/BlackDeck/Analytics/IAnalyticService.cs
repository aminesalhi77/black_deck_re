using System.Collections.Generic;

namespace BlackDeck.Analytics;

public interface IAnalyticService
{
	bool Initialized { get; }

	int ArenaCount { get; }

	void SetPlayerId(string playerId);

	void ArenaStart();

	void CompanyStart(int stage);

	void EventStart(int number);

	void TowerStart(int startFloor);

	void CompanyComplete(int stage);

	void ArenaComplete();

	void EventComplete(int number);

	void TowerComplete(int startFloor);

	void CompanyFailed(int stage);

	void ArenaFailed();

	void EventFailed(int number);

	void TowerFailed(int startFloor);

	void TrackCustomEvent(string key, string id, Dictionary<string, object> eventData);

	void TrackCustomEvent(string key, Dictionary<string, object> eventData);

	void SetOverrideAnalytics(int ABTestsVersion);

	void TrackEvent(string eventId, string stringParam1, string stringParam2);

	void TrackSoftIncome(int amount, int total, string place);

	void TrackHardIncome(int amount, int total, string place);

	void TrackSoftOutcome(int amount, int total, string place);

	void TrackHardOutcome(int amount, int total, string place);

	void Click(string click);

	void TrackCustomEvent(string key, int param1, int param2, Dictionary<string, object> extra, Dictionary<string, object> extra2, string tag);

	void TrackCustomEvent(string key, int param1, int param2, int param3, Dictionary<string, object> extra, Dictionary<string, object> extra2, string tag);

	void TrackCustomEvent0(string key, int param1, int param2, int param3, string extra, Dictionary<string, object> extra2, string tag);

	void TrackCustomEventSimple(string key, int param1, int param2, string extra, string extra2, string tag);

	void LogStartResources(int gems, int coins);

	void TrackErrorEvent(string name, string condition, string message);

	void TrackErrorEvent(string name, string message);

	void TrackApplicationLoaded();

	void TrackRewardedOffer(string place, string extra = "");

	void TrackInterstitialOffer(string place, string extra = "");
}
