namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GuildBossPanel : BaseElement
{
	[SerializeField]
	private TMP_Text nameText; //Field offset: 0x30
	[SerializeField]
	private DownloadImage icon; //Field offset: 0x38
	[SerializeField]
	private TimerBarUI timerBar; //Field offset: 0x40
	private IFeatureGuildBoss _featureGuildBoss; //Field offset: 0x48
	private IFeatureTimer _featureTimer; //Field offset: 0x50
	private IConfigGuildBoss _bossConfig; //Field offset: 0x58
	private bool _isTimerState; //Field offset: 0x60

	public GuildBossPanel() { }

	public virtual void OnCreate() { }

	private void OnTimerUpdated() { }

	public virtual void ResetElement() { }

	public void Setup(IConfigGuildBoss bossConfig, bool isTimerState = true) { }

}

