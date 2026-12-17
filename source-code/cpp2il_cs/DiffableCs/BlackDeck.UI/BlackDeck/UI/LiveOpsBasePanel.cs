namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public abstract class LiveOpsBasePanel : PoolElement
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass23_0
	{
		[Nullable(0)]
		public string id; //Field offset: 0x10

		public <>c__DisplayClass23_0() { }

		[NullableContext(0)]
		internal bool <SetupEventPanel>b__0(LiveOpsItemPanel p) { }

	}

	[CompilerGenerated]
	private Action OnClosed; //Field offset: 0x50
	[CompilerGenerated]
	private Action OnEventVisibilityChanged; //Field offset: 0x58
	[SerializeField]
	protected GameObject emptyEventsPanel; //Field offset: 0x60
	[SerializeField]
	[Space]
	protected ShopButton shopButton; //Field offset: 0x68
	[SerializeField]
	[Space]
	protected ScrollRect scrollRect; //Field offset: 0x70
	protected List<LiveOpsItemPanel> _panels; //Field offset: 0x78
	[Nullable(2)]
	protected IConfigLiveOpsEvent _shopEventConfig; //Field offset: 0x80
	protected List<LiveOpsItemPanel> _startedUnlockedPanels; //Field offset: 0x88
	protected List<LiveOpsItemPanel> _startedLockedPanels; //Field offset: 0x90
	protected List<LiveOpsItemPanel> _announcedPanels; //Field offset: 0x98
	protected List<LiveOpsItemPanel> _finishedPanels; //Field offset: 0xA0
	protected IFeatureLiveOps _featureLiveOps; //Field offset: 0xA8

	public event Action OnClosed
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public event Action OnEventVisibilityChanged
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	protected LiveOpsBasePanel() { }

	[CompilerGenerated]
	private int <SetPanelsSibling>b__28_0(LiveOpsItemPanel x, LiveOpsItemPanel y) { }

	[CompilerGenerated]
	public void add_OnClosed(Action value) { }

	[CompilerGenerated]
	public void add_OnEventVisibilityChanged(Action value) { }

	public override bool CanBeClosed() { }

	private void ClearPanels() { }

	protected void InvokeVisibilityChangedEvent() { }

	public void OnBackClicked() { }

	public virtual void OnCreate() { }

	public void OnShopClicked() { }

	[CompilerGenerated]
	public void remove_OnClosed(Action value) { }

	[CompilerGenerated]
	public void remove_OnEventVisibilityChanged(Action value) { }

	protected void RemoveLiveOpsItemPanel(LiveOpsItemPanel panel) { }

	public virtual void ResetElement() { }

	private void SetPanelsSibling(List<LiveOpsItemPanel> panels) { }

	protected void SetupEventPanel(string id, LiveOpsEventType eventType, LiveOpsStatus eventStatus) { }

	public override void SetupEvents(IConfigLiveOpsGroup eventGroup) { }

	protected void SetupShop(string id, LiveOpsStatus status) { }

	protected void SortPanels() { }

	public override void UpdateEvent(string id) { }

}

