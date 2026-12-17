namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class ForgeWindow : BaseWindow, ITopPanelWindow
{
	[SerializeField]
	[Space]
	private TopPanel topPanel; //Field offset: 0x118
	[SerializeField]
	private FuseTabContent fuseTabContent; //Field offset: 0x120

	public override ITopPanel TopPanel
	{
		 get { } //Length: 8
	}

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public ForgeWindow() { }

	public override ITopPanel get_TopPanel() { }

	public virtual WindowType get_WindowType() { }

	public virtual void OnCreate() { }

	protected virtual void OnOpen() { }

	protected virtual void ResetWindow() { }

	private void SetupFusion() { }

}

