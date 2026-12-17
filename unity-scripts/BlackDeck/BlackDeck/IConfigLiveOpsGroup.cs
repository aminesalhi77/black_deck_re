using System.Collections.Generic;

namespace BlackDeck;

public interface IConfigLiveOpsGroup
{
	string GroupId { get; }

	string GroupPanelTag { get; }

	string BackgroundImage { get; }

	string TabButtonImage { get; }

	string IconName { get; }

	int Priority { get; }

	bool NeedShowSingleButton { get; }

	IReadOnlyList<ConfigEnums.LiveOpsEventType> BlockAlertsTypes { get; }
}
