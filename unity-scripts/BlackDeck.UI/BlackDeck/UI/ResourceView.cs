using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class ResourceView : BaseElement
{
	[SerializeField]
	private DownloadImage icon;

	[SerializeField]
	private TMP_Text countText;

	private ConfigEnums.ResourceType _resourceType;

	private const string CountString = "x{0}";

	public ConfigEnums.ResourceType ResourceType => ConfigEnums.ResourceType.Experience;

	public void Setup(ConfigEnums.ResourceType resourceType, int amount)
	{
	}

	public override void ResetElement()
	{
	}
}
