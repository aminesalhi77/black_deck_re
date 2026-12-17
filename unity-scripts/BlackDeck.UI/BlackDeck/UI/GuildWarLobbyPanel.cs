using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class GuildWarLobbyPanel : BaseElement
{
	[SerializeField]
	private GameObject activeState;

	[SerializeField]
	private GameObject lockState;

	[SerializeField]
	private RectTransform rootTrasform;

	[SerializeField]
	private TimerBarUI timerBarUI;

	[Space]
	[SerializeField]
	private RectTransform nameTextRect;

	[Space]
	[SerializeField]
	private GameObject notEnoughChampionsPanel;

	[SerializeField]
	private TMP_Text notEnoughChampionsText;

	[Space]
	[SerializeField]
	private GameObject pointsPanel;

	[SerializeField]
	private GuildWarPointsBar pointsBar;

	[SerializeField]
	[Space]
	private GameObject guildWarImage;

	[Space]
	[SerializeField]
	private GameObject leaguePanel;

	[SerializeField]
	private DownloadImage leagueImage;

	[SerializeField]
	private GameObject leaguePositionPanel;

	[SerializeField]
	private TMP_Text leaguePositionText;

	private IFeatureTimer _featureTimer;

	private IFeatureGuildWar _featureGuildWar;

	private IFeatureGuilds _featureGuilds;

	private DisabledState _disabledState;

	private readonly int _leftMinutesWarForShowPanel;

	private string _localizeKey;

	private string _leagueUpPositionFormat;

	private string _leagueStayPositionFormat;

	private string _leagueDownPositionFormat;

	private float _nameRectPosY;

	public override void OnCreate()
	{
	}

	public void Setup()
	{
	}

	public override void ResetElement()
	{
	}

	private void OnGuildChanged(NetworkGuildInfo guildInfo)
	{
	}

	private void OnGuildWarsChanged()
	{
	}

	private void UpdateInfo()
	{
	}

	private void OnTimerUpdated()
	{
	}
}
