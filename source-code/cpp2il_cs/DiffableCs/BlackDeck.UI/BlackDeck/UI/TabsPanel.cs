namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class TabsPanel : BaseElement
{
	[Nullable(0)]
	internal class Tab
	{
		public SwapStateButton tabButton; //Field offset: 0x10
		public GameObject contentState; //Field offset: 0x18

		public Tab() { }

	}

	[CompilerGenerated]
	private Action<TabInfo> OnTabSelected; //Field offset: 0x30
	[SerializeField]
	protected Tab[] tabs; //Field offset: 0x38
	protected int _currentTabIndex; //Field offset: 0x40

	public event Action<TabInfo> OnTabSelected
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public int CurrentTabIndex
	{
		 get { } //Length: 8
	}

	public IReadOnlyList<Tab> Tabs
	{
		 get { } //Length: 8
	}

	public TabsPanel() { }

	[CompilerGenerated]
	public void add_OnTabSelected(Action<TabInfo> value) { }

	public int get_CurrentTabIndex() { }

	public IReadOnlyList<Tab> get_Tabs() { }

	public void OnTabTap(int index) { }

	[CompilerGenerated]
	public void remove_OnTabSelected(Action<TabInfo> value) { }

	public virtual void ResetElement() { }

	public override void SelectTab(TabInfo tabInfo, bool suppressEventIfSameTab = true) { }

	public override void Setup() { }

}

