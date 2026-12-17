using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class FragmentSummonCardsGridPanel : PoolElement
{
	[SerializeField]
	private TMP_Text headerRankText;

	[SerializeField]
	private TMP_Text headerTitleText;

	[SerializeField]
	private GameObject headerRankLabel;

	[SerializeField]
	private GameObject headerTitleLabel;

	[SerializeField]
	private RectTransform headerRect;

	[Space(10f)]
	[SerializeField]
	private RectTransform gridTransform;

	private readonly List<FragmentSummonCard> _cards;

	private const string CompletedLocalizationKey = "Windows.Summon.FragmentPanel.Completed";

	private const string UnlockedLocalizationKey = "Windows.Summon.FragmentPanel.Unlocked";

	public IReadOnlyList<FragmentSummonCard> Cards => null;

	public void Setup(FragmentSummonDynamicGridController gridDynamic)
	{
	}

	public override void ResetElement()
	{
	}

	private void SetupHeader(bool showRankPanel, bool showTitlePanel)
	{
	}
}
