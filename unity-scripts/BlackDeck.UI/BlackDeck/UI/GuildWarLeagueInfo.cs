using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class GuildWarLeagueInfo : BaseElement
{
	[SerializeField]
	private DownloadImage leagueIcon;

	[SerializeField]
	private TMP_Text leagueNameText;

	[SerializeField]
	private GameObject arrowUp;

	[SerializeField]
	private GameObject arrowDown;

	[SerializeField]
	private GameObject equal;

	[SerializeField]
	private TMP_Text leaguePositionText;

	[SerializeField]
	private TMP_Text totalPointsText;

	[SerializeField]
	[Space]
	private ParticlePlay particlePlay;

	[SerializeField]
	private List<LeagueColor> leagueColors;

	private readonly Dictionary<ConfigEnums.GuildWarLeague, Color> _leagueColors;

	private IFeatureGuildWar _featureGuildWar;

	public override void OnCreate()
	{
	}

	public void Setup(ConfigEnums.GuildWarLeague league, bool isLeagueUp, bool isLeagueDown, bool isLeagueStay, int leaguePosition, int totalPoints)
	{
	}

	public override void ResetElement()
	{
	}
}
