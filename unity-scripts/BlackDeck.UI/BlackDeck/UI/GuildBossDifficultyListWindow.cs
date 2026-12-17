using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class GuildBossDifficultyListWindow : BaseWindowWithData<GuildBossWindowData>, ITopPanelWindow, IGuildWindow
{
	[Serializable]
	public class GuildBossDifficultyAndPanel
	{
		public ConfigEnums.GuildBossDifficulty difficulty;

		public GuildBossDifficultyPanel panel;
	}

	[SerializeField]
	private TopPanel topPanel;

	[SerializeField]
	private DownloadImage backgroundImage;

	[SerializeField]
	private TMP_Text nameText;

	[SerializeField]
	private TMP_Text descriptionText;

	[SerializeField]
	private DownloadImage bannerImage;

	[SerializeField]
	private TimerBarUI timerBar;

	[SerializeField]
	private List<GuildBossDifficultyAndPanel> difficulties;

	[SerializeField]
	private GameObject timerState;

	[SerializeField]
	private GameObject bgDisabledState;

	[SerializeField]
	private GameObject disabledState;

	[SerializeField]
	private TimerBarUI disabledTimerBar;

	private IFeatureGuildBoss _featureGuildBoss;

	private IFeatureTimer _featureTimer;

	private IConfigGuildBoss _bossConfig;

	private bool _isActiveState;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public ITopPanel TopPanel => null;

	public override void OnCreate()
	{
	}

	protected override void OnOpen()
	{
	}

	public override void OnVisible()
	{
	}

	protected override void ResetWindow()
	{
	}

	public void OpenGuildChatOnClick()
	{
	}

	public void OnInfoTap()
	{
	}

	private void OnTimerUpdated()
	{
	}
}
