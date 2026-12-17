namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GuildWarWeekState : GuildWarBaseState
{
	[SerializeField]
	private GuildWarLeagueInfo leagueInfo; //Field offset: 0x68
	[SerializeField]
	private GameObject timerState; //Field offset: 0x70
	[SerializeField]
	private GameObject titleState; //Field offset: 0x78
	[SerializeField]
	private GameObject saturdayState; //Field offset: 0x80
	[SerializeField]
	private TimerBarUI timerBar; //Field offset: 0x88
	[SerializeField]
	private TMP_Text titleText; //Field offset: 0x90
	private WarTab _warTab; //Field offset: 0x98

	public GuildWarWeekState() { }

	private void OnGuildChanged(NetworkGuildInfo guildInfo) { }

	private void OnTimerUpdated() { }

	public virtual void ResetElement() { }

	protected virtual void Setup(WarTab warTab) { }

	private void UpdateLeagueInfo() { }

}

