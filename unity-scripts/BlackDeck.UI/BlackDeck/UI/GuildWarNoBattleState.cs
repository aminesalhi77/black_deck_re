using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class GuildWarNoBattleState : GuildWarBaseState
{
	[SerializeField]
	private TMP_Text countText;

	[SerializeField]
	private TimerBarUI timerBar;

	[SerializeField]
	private TMP_Text championsButtonText;

	[SerializeField]
	private TMP_Text descriptionText;

	[SerializeField]
	private TMP_Text pointsText;

	[SerializeField]
	private DownloadImage noGuildBackImage;

	[SerializeField]
	private GameObject championIconState;

	[SerializeField]
	private GameObject noEnemyGuildState;

	[SerializeField]
	private GameObject championsButtonState;

	[SerializeField]
	private GameObject pointsState;

	protected override void Setup(WarTab warTab)
	{
	}

	public override void ResetElement()
	{
	}

	public void OnChampionsTapHandler()
	{
	}

	private void OnTimerUpdated()
	{
	}
}
