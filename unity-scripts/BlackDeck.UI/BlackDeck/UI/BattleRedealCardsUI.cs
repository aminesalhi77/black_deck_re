using UnityEngine;

namespace BlackDeck.UI;

public class BattleRedealCardsUI : BaseElement
{
	[SerializeField]
	private RectTransform buttonRect;

	[SerializeField]
	private GameObject adRewardLabel;

	[SerializeField]
	private GameObject adSkipTicketLabel;

	private IFeatureAdRewards _featureAdRewards;

	private IFeaturePreBattleWindows _featurePreBattleWindows;

	private IFeatureBattle _featureBattle;

	private IFeatureApplication _featureApplication;

	private IFeatureAutoGrinding _featureAutoGrinding;

	public void OnOpen()
	{
	}

	public override void ResetElement()
	{
	}

	private void OnAdRewardShowed()
	{
	}

	public void OnButtonClick()
	{
	}

	public void Hide()
	{
	}
}
