using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class BattlePassInfoPopUp : BaseWindowWithData<BattlePassInfoPopUpData>
{
	[Space]
	[SerializeField]
	private EffectScroll scroll;

	[Space]
	[SerializeField]
	private TMP_Text regularRewardText;

	[SerializeField]
	private TMP_Text eliteRewardText;

	[SerializeField]
	private TMP_Text heroRewardText;

	[SerializeField]
	private TMP_Text premiumRewardText;

	[Space]
	[SerializeField]
	private GameObject tournamentState;

	[SerializeField]
	private List<LiveOpsPlayerInfo> tournamentRewards;

	[SerializeField]
	private TMP_Text tournamentText;

	private IFeatureLiveOps _featureLiveOps;

	private const string rewardFormat = "x{0}";

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public override void OnCreate()
	{
	}

	protected override void OnOpen()
	{
	}
}
