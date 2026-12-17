using System;

namespace BlackDeck.UI;

public class GuildWarChampionsPopUpDynamicController
{
	public NetworkGuildWarChampion Champion { get; private set; }

	public bool IsPlanningState { get; private set; }

	public bool IsSelectable { get; private set; }

	public bool IsSelectDisabled { get; private set; }

	public Action<NetworkGuildWarChampion> OnSelected { get; }

	public Action<NetworkGuildWarChampion> OnDeselected { get; }

	public GuildWarChampionsPopUpDynamicController(NetworkGuildWarChampion champion, bool isPlanningState, bool isSelectable, bool isSelectDisabled, Action<NetworkGuildWarChampion> onSelected, Action<NetworkGuildWarChampion> onDeselected)
	{
	}

	public void UpdateController(NetworkGuildWarChampion champion, bool isPlanningState, bool isSelectable, bool isSelectDisabled)
	{
	}
}
