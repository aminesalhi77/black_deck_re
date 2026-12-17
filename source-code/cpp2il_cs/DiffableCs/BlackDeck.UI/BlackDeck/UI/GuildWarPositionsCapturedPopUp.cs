namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class GuildWarPositionsCapturedPopUp : BaseWindowWithData<GuildWarPositionsCapturedPopUpData>, IGuildWindow
{
	[Header("Controller")]
	[SerializeField]
	private TMP_Text descriptionText; //Field offset: 0x120
	[SerializeField]
	private TMP_Text pointsText; //Field offset: 0x128
	private IFeatureGuildWar _featureGuildWar; //Field offset: 0x130
	private IFeatureGuilds _featureGuilds; //Field offset: 0x138

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public GuildWarPositionsCapturedPopUp() { }

	public virtual WindowType get_WindowType() { }

	public virtual void OnCreate() { }

	private void OnGuildWarsChanged() { }

	protected virtual void OnOpen() { }

	protected virtual void ResetWindow() { }

}

