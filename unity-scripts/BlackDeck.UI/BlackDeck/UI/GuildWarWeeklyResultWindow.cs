using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class GuildWarWeeklyResultWindow : BaseWindowWithData<GuildWarWeeklyResultData>, IGuildWindow
{
	[SerializeField]
	private DownloadImage backgroundImage;

	[SerializeField]
	private TMP_Text timeIntervalText;

	[SerializeField]
	private GuildWarLeagueInfo leagueInfo;

	[Space]
	[SerializeField]
	protected LootPanel lootPanel;

	private IFeatureGuildWar _featureGuildWar;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public override void OnCreate()
	{
	}

	protected override void OnOpen()
	{
	}

	protected override void ResetWindow()
	{
	}

	public override void OnBack()
	{
	}

	private void SetupTimeInterval()
	{
	}

	public void OnClaimTap()
	{
	}
}
