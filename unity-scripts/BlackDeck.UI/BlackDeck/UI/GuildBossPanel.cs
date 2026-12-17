using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class GuildBossPanel : BaseElement
{
	[SerializeField]
	private TMP_Text nameText;

	[SerializeField]
	private DownloadImage icon;

	[SerializeField]
	private TimerBarUI timerBar;

	private IFeatureGuildBoss _featureGuildBoss;

	private IFeatureTimer _featureTimer;

	private IConfigGuildBoss _bossConfig;

	private bool _isTimerState;

	public override void OnCreate()
	{
	}

	public void Setup(IConfigGuildBoss bossConfig, bool isTimerState = true)
	{
	}

	public override void ResetElement()
	{
	}

	private void OnTimerUpdated()
	{
	}
}
