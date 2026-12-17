using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class RequestFragmentsButton : BaseElement
{
	[Space]
	[SerializeField]
	private GameObject commonState;

	[SerializeField]
	private GameObject noActiveRequestPanel;

	[SerializeField]
	private GameObject activeRequestPanel;

	[SerializeField]
	private TMP_Text commonStateButtonText;

	[Space]
	[SerializeField]
	private GameObject legendarySundayState;

	[SerializeField]
	private GameObject legendarySundayNoRequestState;

	[SerializeField]
	private ScaleAnim legendarySundayIconGlowAnimation;

	[Space]
	[SerializeField]
	private TimerBarUI timerBar;

	[SerializeField]
	[Space]
	private GameObject alertState;

	private IFeatureTimer _featureTimer;

	private IFeatureGuilds _featureGuilds;

	private IFeatureRank _featureRank;

	private readonly string _localizeWindowsKey;

	private readonly string _localizeInfoKey;

	public void Setup()
	{
	}

	public override void ResetElement()
	{
	}

	public void OnRequestFragmentsTap()
	{
	}

	private void OnUserRoleChanged(bool isPromoted)
	{
	}

	private void OnTimerUpdated()
	{
	}

	private void DataEventGuildFragmentsHelpChangedHandler(IEventBase eventBase)
	{
	}

	private void DataEventGuildLegendarySundayChangedHandler(IEventBase eventBase)
	{
	}

	private void UpdateButton()
	{
	}

	private void UpdateTimerBar(bool isCooldown)
	{
	}

	private void UpdateAlert()
	{
	}
}
