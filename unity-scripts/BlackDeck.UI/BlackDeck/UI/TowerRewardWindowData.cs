using System.Collections.Generic;

namespace BlackDeck.UI;

public class TowerRewardWindowData : WindowData
{
	public IReadOnlyList<IDataModelItem> Rewards { get; }

	public TowerRewardWindowData(IReadOnlyList<IDataModelItem> rewards)
	{
	}
}
