using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class LiveOpsLeaderboardRewards : BaseElement
{
	[SerializeField]
	private TMP_Text tournamentRules;

	[SerializeField]
	private Transform tournamentRulesRoot;

	private readonly List<LiveOpsPlayerInfo> _tournamentRewards;

	public void Setup(string tournamentRulesText, IConfigLiveOpsEvent tournamentConfig)
	{
	}

	public override void ResetElement()
	{
	}
}
