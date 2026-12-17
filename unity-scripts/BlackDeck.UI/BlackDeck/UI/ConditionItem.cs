using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class ConditionItem : PoolElement
{
	[SerializeField]
	private DownloadImage icon;

	[SerializeField]
	private TMP_Text label;

	[SerializeField]
	private ArenaLeagueIcon arenaLeagueIcon;

	[SerializeField]
	private TMP_Text arenaLeagueLabel;

	public void Setup(IConfigStatisticCondition config)
	{
	}

	public override void ResetElement()
	{
	}

	private void SetupArenaLeague(int leagueId)
	{
	}
}
