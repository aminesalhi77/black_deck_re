using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class GuildWarResultPanel : PoolElement
{
	[Space]
	[SerializeField]
	private DownloadImage leagueImage;

	[SerializeField]
	private TMP_Text leagueText;

	[SerializeField]
	[Space]
	private TMP_Text warDateText;

	[Space]
	[SerializeField]
	private TMP_Text stateText;

	[SerializeField]
	private GameObject drawState;

	[SerializeField]
	private GameObject defeatState;

	[SerializeField]
	private GameObject victoryState;

	[Space]
	[SerializeField]
	private GuildWarPointsBar pointsBar;

	[Space]
	[SerializeField]
	private GuildWarResultLootPanel lootPanel;

	[Space]
	[SerializeField]
	private float baseRectHeight;

	[SerializeField]
	private bool isCalculateHeight;

	private IFeatureGuilds _featureGuilds;

	private IFeatureGuildWar _featureGuildWar;

	private string _enemyGuildId;

	private const string ResultPopUpLocKey = "PopUps.Guilds.GuildWar.ResultPopUp.";

	public override void OnCreate()
	{
	}

	public void Setup(IGuildWarDayliReward rewardData)
	{
	}

	public override void ResetElement()
	{
	}

	public void OnLeftGuildIconTap()
	{
	}

	public void OnRightGuildIconTap()
	{
	}
}
