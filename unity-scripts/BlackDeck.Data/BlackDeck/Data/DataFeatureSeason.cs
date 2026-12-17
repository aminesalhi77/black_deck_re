using System.Collections.Generic;

namespace BlackDeck.Data;

public class DataFeatureSeason : DataFeatureBase
{
	public readonly int DefaultWeek;

	private DataFeatureLiveOps _dataFeatureLiveOps;

	private DataFeatureTimer _dataFeatureTimer;

	public Dictionary<string, int> ShownNewWeekPopUps;

	internal override void OnInitialize(IDataContext context)
	{
	}

	public bool IsSeasonActiveAndUnlocked(string? eventId)
	{
		return false;
	}

	public List<string> GetAvailableSeasonSummonWeekPopUpIds()
	{
		return null;
	}

	public bool IsNewWeekPopUpAvailable(string seasonId)
	{
		return false;
	}

	public int? GetCurrentWeek(string seasonId)
	{
		return null;
	}
}
