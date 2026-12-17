using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class GuildBossRewardListPopUp : BaseWindowWithData<GuildBossDifficultyWindowData>, IGuildWindow
{
	[SerializeField]
	private GuildBossRewardPanel rewardMinPanel;

	[SerializeField]
	private GuildBossRewardPanel rewardNormalPanel;

	[SerializeField]
	private GuildBossRewardPanel rewardGoodPanel;

	[SerializeField]
	private GuildBossRewardPanel rewardMaxPanel;

	[SerializeField]
	private RectTransform pointerRect;

	[SerializeField]
	private TMP_Text scoreText;

	[SerializeField]
	private TimerBarUI timerBar;

	[SerializeField]
	private GuildBossProgressPanel progressPanel;

	private IFeatureGuildBoss _featureGuildBoss;

	private IFeatureTimer _featureTimer;

	private GuildBossRewardPanel[] rewardPanels;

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

	private void OnTimerUpdated()
	{
	}
}
