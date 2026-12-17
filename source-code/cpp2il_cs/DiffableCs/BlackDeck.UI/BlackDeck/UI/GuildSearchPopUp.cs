namespace BlackDeck.UI;

public class GuildSearchPopUp : BaseGuildListWindow
{

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public GuildSearchPopUp() { }

	public virtual WindowType get_WindowType() { }

	private void OnJoinLeaveGuild() { }

	protected virtual void OnOpen() { }

	public virtual void ResetElement() { }

}

