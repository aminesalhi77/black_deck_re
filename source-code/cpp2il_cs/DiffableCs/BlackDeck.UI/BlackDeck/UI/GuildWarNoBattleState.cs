namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GuildWarNoBattleState : GuildWarBaseState
{
	[SerializeField]
	private TMP_Text countText; //Field offset: 0x68
	[SerializeField]
	private TimerBarUI timerBar; //Field offset: 0x70
	[SerializeField]
	private TMP_Text championsButtonText; //Field offset: 0x78
	[SerializeField]
	private TMP_Text descriptionText; //Field offset: 0x80
	[SerializeField]
	private TMP_Text pointsText; //Field offset: 0x88
	[SerializeField]
	private DownloadImage noGuildBackImage; //Field offset: 0x90
	[SerializeField]
	private GameObject championIconState; //Field offset: 0x98
	[SerializeField]
	private GameObject noEnemyGuildState; //Field offset: 0xA0
	[SerializeField]
	private GameObject championsButtonState; //Field offset: 0xA8
	[SerializeField]
	private GameObject pointsState; //Field offset: 0xB0

	public GuildWarNoBattleState() { }

	public void OnChampionsTapHandler() { }

	private void OnTimerUpdated() { }

	public virtual void ResetElement() { }

	protected virtual void Setup(WarTab warTab) { }

}

