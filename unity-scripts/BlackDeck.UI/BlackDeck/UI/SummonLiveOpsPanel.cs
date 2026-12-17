using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class SummonLiveOpsPanel : BaseElement
{
	[SerializeField]
	private TimerBarUI timer;

	[SerializeField]
	private LootItem lootItem;

	[SerializeField]
	private TextMeshProUGUI progressBarText;

	[SerializeField]
	private Slider progressBar;

	[SerializeField]
	private RectTransform infoButton;

	[SerializeField]
	private SummonLiveOpsAlert liveOpsAlert;

	private IFeatureLiveOps _featureLiveOps;

	private IFeatureSummon _featureSummon;

	private IFeatureTimer _featureTimer;

	private IConfigLiveOpsEvent _liveOpsConfig;

	private string _eventId;

	public override void OnCreate()
	{
	}

	public void Setup(string eventId)
	{
	}

	private void FeatureSummonOnOnSummon(IDataEventSummon obj)
	{
	}

	private void UpdateText()
	{
	}

	public override void ResetElement()
	{
	}

	private void UpdateProgressBar()
	{
	}

	public void InfoButtonCLick()
	{
	}
}
