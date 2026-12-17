namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class SparringPitWindow : BaseWindow, ITopPanelWindow
{
	[SerializeField]
	private TopPanel topPanel; //Field offset: 0x118
	[SerializeField]
	private Transform slotsRoot; //Field offset: 0x120
	[SerializeField]
	private RectTransform infoButtonRect; //Field offset: 0x128
	private IFeatureSparringPit _featureSparringPit; //Field offset: 0x130
	private readonly List<SparringPitSlot> _slots; //Field offset: 0x138

	public override ITopPanel TopPanel
	{
		 get { } //Length: 8
	}

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public SparringPitWindow() { }

	public override ITopPanel get_TopPanel() { }

	public virtual WindowType get_WindowType() { }

	public void OnInfoTap() { }

	protected virtual void OnOpen() { }

	private void OnResourceChanged(IEventBase eventBase) { }

	public virtual void OnVisible() { }

	private void Refresh() { }

	protected virtual void ResetWindow() { }

}

