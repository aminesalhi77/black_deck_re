namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class GuildCreatedJoinedPopUp : BaseWindowWithData<GuildInfoWindowData>, IGuildWindow
{
	[SerializeField]
	private GuildIconName icon; //Field offset: 0x120
	private IFeatureGuilds _featureGuilds; //Field offset: 0x128
	private NetworkGuildInfo _guildInfo; //Field offset: 0x130
	private bool _isShow; //Field offset: 0x138

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public GuildCreatedJoinedPopUp() { }

	public virtual WindowType get_WindowType() { }

	public virtual void Hide(bool animated = true) { }

	public virtual void OnCreate() { }

	protected virtual void OnOpen() { }

	protected virtual void ResetWindow() { }

}

