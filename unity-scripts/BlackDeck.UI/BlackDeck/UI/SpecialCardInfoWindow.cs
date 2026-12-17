using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class SpecialCardInfoWindow : BaseWindow
{
	[SerializeField]
	[Header("Unique")]
	private TextMeshProUGUI textLabel;

	[SerializeField]
	private TextMeshProUGUI textInfo;

	[Space]
	[SerializeField]
	private CardFakeUI cardFakeUI;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public void Set(IFeatureCardCollection featureCardCollection, IDeckCard deckCard)
	{
	}

	protected override void ResetWindow()
	{
	}

	public void OnCloseButtonClick()
	{
	}
}
