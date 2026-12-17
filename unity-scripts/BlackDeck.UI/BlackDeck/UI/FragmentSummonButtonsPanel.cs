using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class FragmentSummonButtonsPanel : BaseElement
{
	[SerializeField]
	private GameObject summonButton;

	[SerializeField]
	private GameObject lockedButton;

	[Space]
	[SerializeField]
	private TMP_Text lockedText;

	[SerializeField]
	private TMP_Text priceText;

	[Space]
	[SerializeField]
	private RectTransform lockedButtonRect;

	private IFeatureFragmentSummon _featureFragmentSummon;

	private readonly string _fragmentShardFormat;

	public override void ResetElement()
	{
	}

	public void Setup(IDeckCard deckCard)
	{
	}

	private void UpdatePrice(IConfigCard configCard)
	{
	}
}
