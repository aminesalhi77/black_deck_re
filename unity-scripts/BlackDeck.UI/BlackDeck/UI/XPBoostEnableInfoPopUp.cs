using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class XPBoostEnableInfoPopUp : InfoPopUp
{
	[SerializeField]
	private TextMeshProUGUI _descriptionText;

	[SerializeField]
	private TextMeshProUGUI _timerText;

	[SerializeField]
	private TimerBarUI _timer;

	private IXPBoostFeature _xpBoostFeature;

	private IFeatureTimer _featureTimer;

	public override void OnCreate()
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void StateChangedHandler(bool isActive)
	{
	}

	private void TimerUpdatedHandler()
	{
	}

	protected override void OnOpen()
	{
	}
}
