using System.Collections.Generic;

namespace BlackDeck.Features;

public class SeasonPlayerDataModel : ISeasonPlayerDataModel
{
	private readonly IData _data;

	private readonly ISeasonConfigProvider _configProvider;

	public SeasonPlayerDataModel(IData data, ISeasonConfigProvider configProvider)
	{
	}

	public IReadOnlyList<IDataModelLiveOps> GetActiveSeasonEvents()
	{
		return null;
	}

	public Dictionary<string, int> GetNewWeekPopUpSavedData()
	{
		return null;
	}

	public void SaveNewWeekPopUpSavedData(Dictionary<string, int> shownNewWeekPopUps)
	{
	}
}
