using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class DailyRewardsButton : MonoBehaviour
{
	[SerializeField]
	private TextMeshProUGUI timerText;

	[SerializeField]
	[Space]
	private GameObject highlight;

	[SerializeField]
	[Space]
	private Color textColor;

	[SerializeField]
	private Color readyTextColor;

	private string staticTimerText;

	private int _lastRewardsCount;

	private IFeatureTimer _featureTimer;

	private void Awake()
	{
	}

	private void Start()
	{
	}

	private void CheckButtonState()
	{
	}

	private void CheckTimerText()
	{
	}

	public void OnDailyButtonClicked()
	{
	}

	private void OnDestroy()
	{
	}
}
