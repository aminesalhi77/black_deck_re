using System;
using System.Collections.Generic;

namespace BlackDeck.UI;

public abstract class GuildWarPositionPopUpDataBase : WindowData
{
	public Action onActionTap;

	public List<ConfigEnums.GuildWarPosition> Positions;
}
