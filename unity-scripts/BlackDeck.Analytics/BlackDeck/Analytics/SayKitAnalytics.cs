using System.Collections.Generic;

namespace BlackDeck.Analytics;

public class SayKitAnalytics : IAnalyticService
{
	public bool Initialized => false;

	public int ArenaCount => 0;

	public void SetPlayerId(string playerId)
	{
	}

	public void ArenaStart()
	{
	}

	public void CompanyStart(int stage)
	{
	}

	public void EventStart(int number)
	{
	}

	public void TowerStart(int startFloor)
	{
	}

	public void CompanyComplete(int stage)
	{
	}

	public void ArenaComplete()
	{
	}

	public void EventComplete(int number)
	{
	}

	public void TowerComplete(int startFloor)
	{
	}

	public void CompanyFailed(int stage)
	{
	}

	public void ArenaFailed()
	{
	}

	public void EventFailed(int number)
	{
	}

	public void TowerFailed(int startFloor)
	{
	}

	private void LevelStart(string tag, int level)
	{
	}

	private void LevelComplete(string tag, int level)
	{
	}

	private void LevelFailed(string tag, int level)
	{
	}

	public void TrackCustomEvent(string key, Dictionary<string, object> eventData)
	{
	}

	public void TrackCustomEvent(string key, string id, Dictionary<string, object> eventData)
	{
	}

	public void SetOverrideAnalytics(int abTestsVersion)
	{
	}

	public void TrackEvent(string eventId, string stringParam1, string stringParam2)
	{
	}

	public void TrackSoftIncome(int amount, int total, string place)
	{
	}

	public void TrackHardIncome(int amount, int total, string place)
	{
	}

	public void TrackSoftOutcome(int amount, int total, string place)
	{
	}

	public void TrackHardOutcome(int amount, int total, string place)
	{
	}

	public void Click(string click)
	{
	}

	public void TrackCustomEvent(string key, int param1, int param2, Dictionary<string, object> extra, Dictionary<string, object> extra2, string tag)
	{
	}

	public void TrackCustomEvent(string key, int param1, int param2, int param3, Dictionary<string, object> extra, Dictionary<string, object> extra2, string tag)
	{
	}

	public void TrackCustomEvent0(string key, int param1, int param2, int param3, string extra, Dictionary<string, object> extra2, string tag)
	{
	}

	public void TrackCustomEventSimple(string key, int param1, int param2, string extra, string extra2, string tag)
	{
	}

	public void LogStartResources(int gems, int coins)
	{
	}

	private void OverrideLevel()
	{
	}

	public void TrackErrorEvent(string name, string condition, string message)
	{
	}

	public void TrackErrorEvent(string name, string message)
	{
	}

	public void TrackApplicationLoaded()
	{
	}

	public void TrackRewardedOffer(string place, string extra = "")
	{
	}

	public void TrackInterstitialOffer(string place, string extra = "")
	{
	}
}
