namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class GuildBossRewardListPopUp : BaseWindowWithData<GuildBossDifficultyWindowData>, IGuildWindow
{
	[SerializeField]
	private GuildBossRewardPanel rewardMinPanel; //Field offset: 0x120
	[SerializeField]
	private GuildBossRewardPanel rewardNormalPanel; //Field offset: 0x128
	[SerializeField]
	private GuildBossRewardPanel rewardGoodPanel; //Field offset: 0x130
	[SerializeField]
	private GuildBossRewardPanel rewardMaxPanel; //Field offset: 0x138
	[SerializeField]
	private RectTransform pointerRect; //Field offset: 0x140
	[SerializeField]
	private TMP_Text scoreText; //Field offset: 0x148
	[SerializeField]
	private TimerBarUI timerBar; //Field offset: 0x150
	[SerializeField]
	private GuildBossProgressPanel progressPanel; //Field offset: 0x158
	private IFeatureGuildBoss _featureGuildBoss; //Field offset: 0x160
	private IFeatureTimer _featureTimer; //Field offset: 0x168
	private GuildBossRewardPanel[] rewardPanels; //Field offset: 0x170

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public GuildBossRewardListPopUp() { }

	public virtual WindowType get_WindowType() { }

	public virtual void OnCreate() { }

	protected virtual void OnOpen() { }

	private void OnTimerUpdated() { }

	protected virtual void ResetWindow() { }

}

