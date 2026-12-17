using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class FragmentSummonTransitionPanel : BaseElement
{
	[SerializeField]
	private TMP_Text priceText;

	private IFeatureFragmentSummon _featureFragmentSummon;

	private readonly string _fragmentShardFormat;

	public void Setup(IDeckCard deckCard)
	{
	}
}
