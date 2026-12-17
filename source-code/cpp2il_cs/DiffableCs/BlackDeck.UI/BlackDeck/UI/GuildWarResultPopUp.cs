namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
public class GuildWarResultPopUp : BaseWindowWithData<GuildWarResultWindowData>, IGuildWindow
{
	[Nullable(1)]
	[SerializeField]
	[Space]
	private GuildWarResultPanel guildWarResultPanel; //Field offset: 0x120

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public GuildWarResultPopUp() { }

	public virtual WindowType get_WindowType() { }

	public void OnClaimTap() { }

	protected virtual void OnOpen() { }

	protected virtual void ResetWindow() { }

}

