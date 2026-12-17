using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class SummonGodShardUpgradePanel : BaseElement
{
	[SerializeField]
	private CanvasGroup mainCanvas;

	[Space]
	[SerializeField]
	private TMP_Text amountPanelText;

	[SerializeField]
	private DownloadImage shardIcon;

	[Space]
	[SerializeField]
	private GameObject descriptionPanel;

	[SerializeField]
	private GameObject unlockPanel;

	[SerializeField]
	private TMP_Text unlockPanelText;

	[SerializeField]
	private GameObject upgradePanel;

	[SerializeField]
	private TMP_Text upgradePanelText;

	[SerializeField]
	private RectTransform arrowIcon;

	private IFeatureGods _featureGods;

	public CanvasGroup MainCanvas => null;

	public override void OnCreate()
	{
	}

	public void Setup(SummonGodShardItem shardItem)
	{
	}

	public override void ResetElement()
	{
	}
}
