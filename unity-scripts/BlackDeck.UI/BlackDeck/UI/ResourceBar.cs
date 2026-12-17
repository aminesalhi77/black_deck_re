using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class ResourceBar : BaseElement
{
	[SerializeField]
	private TMP_Text _label;

	[SerializeField]
	private DownloadImage _icon;

	private IFeatureResources _featureResources;

	private ConfigEnums.ResourceType _resourceType;

	public override void OnCreate()
	{
	}

	public void Setup(ConfigEnums.ResourceType resourceType)
	{
	}

	public override void ResetElement()
	{
	}

	public void OnPlusButtonClick()
	{
	}

	private void UpdateLabel()
	{
	}
}
