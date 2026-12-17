using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class GuildWarLeaderboardPanel : PoolElement
{
	[Space]
	[SerializeField]
	private Image effectImage;

	[Space]
	[SerializeField]
	private GuildWarLeaderboardPanelEffect[] effectsData;

	[Space]
	[SerializeField]
	private DownloadImage leagueImage;

	[Space]
	[SerializeField]
	private TMP_Text leagueNameText;

	[SerializeField]
	private TMP_Text guildsCountText;

	[SerializeField]
	[Space]
	private Image arrowTopImage;

	[SerializeField]
	private Image arrowDownImage;

	[Space]
	[SerializeField]
	private float baseSizeY;

	[Space]
	[SerializeField]
	private GuildWarLeaderboardWindowDynamicGrid dynamicGrid;

	[Space]
	[SerializeField]
	private RectTransform content;

	[SerializeField]
	private float itemSizeY;

	private IFeatureGuildWar _featureGuildWar;

	private IConfigGuildWar _guildWarConfig;

	private ConfigEnums.GuildWarLeague _league;

	private bool _isExpandState;

	private Dictionary<ConfigEnums.GuildWarLeague, Color> _effectDictCache;

	private readonly List<GuildWarLeaderboardWindowDynamicController> _dynamicControllers;

	private readonly string _guildCountFormat;

	public override void OnCreate()
	{
	}

	public void Setup(ConfigEnums.GuildWarLeague league, IEnumerable<NetworkGuildWarLeaderboard> leaderboard, RectTransform viewport, bool isCurrentWeek)
	{
	}

	public override void ResetElement()
	{
	}

	public void OnPanelClick()
	{
	}

	public void OnRewardsButtonClick()
	{
	}

	private void RefreshArrows()
	{
	}

	private void UpdateSize()
	{
	}
}
