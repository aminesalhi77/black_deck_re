using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class ConverterSelectedPanelElement : SelectedPanelElement
{
	[SerializeField]
	private TMP_Text converterText;

	[SerializeField]
	private DownloadImage converterImage;

	[SerializeField]
	private RectTransform layoutGroupTransform;

	private IFeatureCardConverter _featureCardConverter;

	public override void OnCreate()
	{
	}

	public override void Setup(ICardBase card)
	{
	}

	public override void ResetElement()
	{
	}
}
