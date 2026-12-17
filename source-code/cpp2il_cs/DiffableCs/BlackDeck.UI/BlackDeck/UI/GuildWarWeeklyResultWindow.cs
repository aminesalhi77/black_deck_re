namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class GuildWarWeeklyResultWindow : BaseWindowWithData<GuildWarWeeklyResultData>, IGuildWindow
{
	[SerializeField]
	private DownloadImage backgroundImage; //Field offset: 0x120
	[SerializeField]
	private TMP_Text timeIntervalText; //Field offset: 0x128
	[SerializeField]
	private GuildWarLeagueInfo leagueInfo; //Field offset: 0x130
	[SerializeField]
	[Space]
	protected LootPanel lootPanel; //Field offset: 0x138
	private IFeatureGuildWar _featureGuildWar; //Field offset: 0x140

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public GuildWarWeeklyResultWindow() { }

	public virtual WindowType get_WindowType() { }

	public virtual void OnBack() { }

	public void OnClaimTap() { }

	public virtual void OnCreate() { }

	protected virtual void OnOpen() { }

	protected virtual void ResetWindow() { }

	private void SetupTimeInterval() { }

}

