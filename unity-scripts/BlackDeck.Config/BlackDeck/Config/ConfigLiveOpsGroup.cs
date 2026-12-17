using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class ConfigLiveOpsGroup : IConfigLiveOpsGroup
{
	[SerializeField]
	internal string groupId;

	[SerializeField]
	internal string groupPanelTag;

	[SerializeField]
	internal string backgroundImage;

	[SerializeField]
	internal string tabButtonImage;

	[SerializeField]
	internal string eventButtonImage;

	[SerializeField]
	internal int priority;

	[SerializeField]
	internal bool needShowSingleButton;

	[SerializeField]
	internal List<ConfigEnums.LiveOpsEventType> blockAlertsTypes;

	public string GroupId => null;

	public string GroupPanelTag => null;

	public string BackgroundImage => null;

	public string TabButtonImage => null;

	public string IconName => null;

	public int Priority => 0;

	public bool NeedShowSingleButton => false;

	public IReadOnlyList<ConfigEnums.LiveOpsEventType> BlockAlertsTypes => null;

	public ConfigLiveOpsGroup(string groupId, string groupPanelTag, string backgroundImage, string tabButtonImage, string eventButtonImage, int priority, bool needShowSingleButton, List<ConfigEnums.LiveOpsEventType> blockAlertsTypes)
	{
	}
}
