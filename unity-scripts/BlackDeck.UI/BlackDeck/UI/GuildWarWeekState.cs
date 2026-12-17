using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class GuildWarWeekState : GuildWarBaseState
{
	[SerializeField]
	private GuildWarLeagueInfo leagueInfo;

	[SerializeField]
	private GameObject timerState;

	[SerializeField]
	private GameObject titleState;

	[SerializeField]
	private GameObject saturdayState;

	[SerializeField]
	private TimerBarUI timerBar;

	[SerializeField]
	private TMP_Text titleText;

	private WarTab _warTab;

	protected override void Setup(WarTab warTab)
	{
	}

	private void OnGuildChanged(NetworkGuildInfo guildInfo)
	{
	}

	public override void ResetElement()
	{
	}

	private void UpdateLeagueInfo()
	{
	}

	private void OnTimerUpdated()
	{
	}
}
