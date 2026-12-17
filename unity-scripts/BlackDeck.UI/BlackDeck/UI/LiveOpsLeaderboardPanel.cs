using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class LiveOpsLeaderboardPanel : BaseElement
{
	[SerializeField]
	private Transform contentTransform;

	[Space]
	[Header("Player Info")]
	[SerializeField]
	private DownloadImage playerIconImage;

	[SerializeField]
	private TMP_Text playerRankText;

	[SerializeField]
	private TMP_Text playerNameText;

	[SerializeField]
	private TMP_Text playerLiveOpsPointsText;

	[SerializeField]
	private TMP_Text playerPositionText;

	[SerializeField]
	private EffectGradientText goldenNameEffect;

	private List<LiveOpsPlayerInfo> _liveOpsPlayerInfos;

	private const string LocalizeKey = "Windows.Event.Leaderboard.Place";

	private const string PointsFormat = "<sprite name={0}> {1}";

	public void Setup(IConfigLiveOpsEvent eventConfig, IReadOnlyList<ILiveOpsEntity> leaderboard, IFeatureLiveOps featureLiveOps)
	{
	}

	public override void ResetElement()
	{
	}

	public void SetupPlayerInfo(ILiveOpsEntity player, int position, string liveOpsPointsIconId)
	{
	}
}
