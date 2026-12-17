namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
public abstract class GuildWarPositionPopUpBase : BaseWindowWithData<T>, IGuildWindow
{
	[Nullable(1)]
	[SerializeField]
	private List<GuildWarBastionInfo> bastionInfos; //Field offset: 0x0

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	protected GuildWarPositionPopUpBase`1() { }

	public virtual WindowType get_WindowType() { }

	public void OnActionTap() { }

	protected virtual void OnOpen() { }

	private void SetupPosition(int index, GuildWarPosition position) { }

}

