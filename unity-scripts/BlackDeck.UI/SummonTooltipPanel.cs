using BlackDeck.UI;
using TMPro;
using UnityEngine;

public class SummonTooltipPanel : BaseElement
{
	private const string FeaturedCardLocalizationKey = "Windows.Summon.FeaturedCard";

	[SerializeField]
	private TMP_Text _prefix;

	[SerializeField]
	private TMP_Text _suffix;

	[SerializeField]
	private TMP_Text _featureCardText;

	[SerializeField]
	private RectTransform _featureCardContainer;

	public void Setup(string localizationText)
	{
	}
}
