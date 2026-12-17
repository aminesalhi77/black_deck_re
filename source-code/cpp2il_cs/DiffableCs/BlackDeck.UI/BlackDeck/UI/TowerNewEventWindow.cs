namespace BlackDeck.UI;

public class TowerNewEventWindow : BaseWindow
{
	[Nullable(1)]
	[SerializeField]
	private DownloadImage backgroundImage; //Field offset: 0x118

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public TowerNewEventWindow() { }

	public virtual WindowType get_WindowType() { }

	public void OnClosedClicked() { }

	public void OnEnterClicked() { }

	protected virtual void OnOpen() { }

	protected virtual void ResetWindow() { }

}

