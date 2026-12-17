using UnityEngine.Events;

namespace BlackDeck.UI;

public class TransitionTooltipsWindowData : WindowData
{
	public ConfigEnums.ResourceType? ResourceType { get; }

	public string? SoftCurrency { get; set; }

	public MissionTrigger? MissionTrigger { get; }

	public string EquipmentSetId { get; set; }

	public string Places { get; set; }

	public IConfigCard ConfigCard { get; set; }

	public string LabelText { get; set; }

	public string InfoText { get; set; }

	public UnityAction InfoCallback { get; set; }

	public bool IsHideWhenResourceChange { get; set; }

	public bool IsEmptyState { get; set; }

	public TopBarItem[]? TopBarItems { get; set; }

	public string ShopCategory { get; set; }

	public string[]? ShopPacks { get; set; }

	public string ConvertCategory { get; set; }

	public IConfigCardSkin? ConfigCardSkin { get; }

	public ConfigEnums.ResourceType? AdNotEnoughResource { get; set; }

	public TransitionTooltipsWindowData()
	{
	}

	public TransitionTooltipsWindowData(ConfigEnums.ResourceType? resourceType = null)
	{
	}

	public TransitionTooltipsWindowData(MissionTrigger? missionTrigger = null)
	{
	}

	public TransitionTooltipsWindowData(MissionTrigger? missionTrigger, string infoText)
	{
	}

	public TransitionTooltipsWindowData(string places, string infoText)
	{
	}

	public TransitionTooltipsWindowData(string places, string labelText, string infoText, UnityAction infoCallback)
	{
	}

	public TransitionTooltipsWindowData(IConfigCard cardConfig, string infoText)
	{
	}

	public TransitionTooltipsWindowData(IConfigCardSkin configCardSkin)
	{
	}
}
