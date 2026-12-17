using UnityEngine;

namespace BlackDeck.UI;

public class CardEvolveWindow : BaseCardUpgradeWindow
{
	[SerializeField]
	private GameObject converterState;

	private IFeatureCardEvolve _featureCardEvolve;

	private IFeatureRank _featureRank;

	public void OnFoodConverterButtonClicked()
	{
	}

	protected override void OnOpen()
	{
	}

	protected override void ResetWindow()
	{
	}

	private void OnCardEvolve(IDataEventCardEvolve dataEventCardEvolve)
	{
	}
}
