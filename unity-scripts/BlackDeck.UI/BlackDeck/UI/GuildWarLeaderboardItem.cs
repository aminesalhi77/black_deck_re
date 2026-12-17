using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class GuildWarLeaderboardItem : PoolElement
{
	[Space]
	[SerializeField]
	private PositionIcon positionIcon;

	[Space]
	[SerializeField]
	private Image upStateImage;

	[SerializeField]
	private Image downStateImage;

	[SerializeField]
	[Space]
	private GuildIcon guildcon;

	[SerializeField]
	private TMP_Text nameText;

	[SerializeField]
	[Space]
	private TMP_Text dpText;

	[SerializeField]
	private TMP_Text scoreText;

	[SerializeField]
	[Space]
	private RectTransform dpPanelRect;

	[SerializeField]
	private RectTransform scorePanelRect;

	[Space]
	[SerializeField]
	private GameObject highlightState;

	[SerializeField]
	private int nameTextMaxSymbols;

	private IFeatureGuilds _featureGuilds;

	private NetworkGuildInfo _guildInfo;

	private ConfigEnums.GuildWarLeague _league;

	private bool _isCurrentWeek;

	private readonly string InfoLocKey;

	public override void OnCreate()
	{
	}

	public void Setup(GuildWarLeaderboardWindowDynamicController controller)
	{
	}

	public override void ResetElement()
	{
	}

	public void OnLeaderboardElementClick()
	{
	}

	public void OnPositionIconClick()
	{
	}

	public void OnDeckpowerPanelClick()
	{
	}

	public void OnScorePanelClick()
	{
	}
}
