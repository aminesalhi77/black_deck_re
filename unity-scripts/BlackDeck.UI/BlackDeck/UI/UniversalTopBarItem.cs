using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class UniversalTopBarItem : BaseElement
{
	[SerializeField]
	private TMP_Text label;

	[SerializeField]
	private DownloadImage icon;

	[SerializeField]
	[Space]
	private Vector2 sizeGap;

	[SerializeField]
	private float charSize;

	private IFeatureResources _featureResources;

	private ConfigEnums.ResourceType _resourceType;

	private string? _softCurrency;

	public override void OnCreate()
	{
	}

	public void Setup(ConfigEnums.ResourceType resourceType)
	{
	}

	public void Setup(string softCurrency)
	{
	}

	public override void ResetElement()
	{
	}

	private void SetIcon(string iconName)
	{
	}

	private void UpdateResource()
	{
	}

	private void OnSoftCurrencyChanged(IEventBase eventBase)
	{
	}

	private void UpdateSoftCurrency()
	{
	}

	private void SetLabel(string value)
	{
	}

	public void ShowInfoPopUp()
	{
	}
}
