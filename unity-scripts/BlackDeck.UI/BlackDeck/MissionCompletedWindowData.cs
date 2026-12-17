using System.Collections.Generic;
using BlackDeck.UI;

namespace BlackDeck;

public class MissionCompletedWindowData : WindowData
{
	public IReadOnlyList<IDataModelItem> Loots;

	public string MissionName;

	public MissionCompletedWindowData(IReadOnlyList<IDataModelItem> loots, string missionName)
	{
	}
}
