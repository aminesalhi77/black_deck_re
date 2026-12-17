namespace BlackDeck.UI;

public class KickedPopUp : BaseWindow, IGuildWindow
{
	[Nullable(1)]
	private IFeatureGuilds _featureGuilds; //Field offset: 0x118

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public KickedPopUp() { }

	public virtual WindowType get_WindowType() { }

	public virtual void OnCreate() { }

	protected virtual void OnOpen() { }

}

