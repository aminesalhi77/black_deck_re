namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class GuildPastWarsResultPopUp : BaseWindowWithData<GuildWarResultWindowData>, IGuildWindow
{
	[SerializeField]
	[Space]
	private EffectScroll scroll; //Field offset: 0x120
	[SerializeField]
	private RectTransform resultPanelsParent; //Field offset: 0x128
	private List<GuildWarResultPanel> _guildWarResultPanels; //Field offset: 0x130

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public GuildPastWarsResultPopUp() { }

	public virtual WindowType get_WindowType() { }

	public void OnClaimAllTap() { }

	protected virtual void OnOpen() { }

	protected virtual void ResetWindow() { }

}

