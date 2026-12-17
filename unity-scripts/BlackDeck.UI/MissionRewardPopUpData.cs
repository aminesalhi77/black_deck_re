using System;
using System.Collections.Generic;
using BlackDeck;
using BlackDeck.UI;

public class MissionRewardPopUpData : WindowData
{
	public string Title;

	public IReadOnlyList<IDataModelItem> Loot;

	public Action OnHide;
}
