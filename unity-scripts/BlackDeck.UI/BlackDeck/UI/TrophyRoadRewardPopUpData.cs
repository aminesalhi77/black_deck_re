using System;
using System.Collections.Generic;

namespace BlackDeck.UI;

public class TrophyRoadRewardPopUpData : MissionRewardPopUpData
{
	public string PackageSpriteName { get; }

	public TrophyRoadRewardPopUpData(string packageSpriteName, string title, IReadOnlyList<IDataModelItem> loot, Action onHide)
	{
	}
}
