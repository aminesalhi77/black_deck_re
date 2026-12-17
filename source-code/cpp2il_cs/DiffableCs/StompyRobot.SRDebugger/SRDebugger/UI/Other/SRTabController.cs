namespace SRDebugger.UI.Other;

[Nullable(0)]
[NullableContext(1)]
public class SRTabController : SRMonoBehaviourEx
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Comparison<SRTab> <>9__17_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal int <SortTabs>b__17_0(SRTab t1, SRTab t2) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass15_0
	{
		[Nullable(0)]
		public SRTabController <>4__this; //Field offset: 0x10
		[Nullable(0)]
		public SRTab tab; //Field offset: 0x18

		public <>c__DisplayClass15_0() { }

		internal void <AddTab>b__0() { }

	}

	private readonly SRList<SRTab> _tabs; //Field offset: 0x30
	private SRTab _activeTab; //Field offset: 0x38
	[RequiredField]
	public RectTransform TabButtonContainer; //Field offset: 0x40
	[RequiredField]
	public SRTabButton TabButtonPrefab; //Field offset: 0x48
	[RequiredField]
	public RectTransform TabContentsContainer; //Field offset: 0x50
	[RequiredField]
	public RectTransform TabHeaderContentContainer; //Field offset: 0x58
	[RequiredField]
	public Text TabHeaderText; //Field offset: 0x60
	[CompilerGenerated]
	private Action<SRTabController, SRTab> ActiveTabChanged; //Field offset: 0x68

	public event Action<SRTabController, SRTab> ActiveTabChanged
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public SRTab ActiveTab
	{
		 get { } //Length: 8
		 set { } //Length: 4
	}

	public IList<SRTab> Tabs
	{
		 get { } //Length: 80
	}

	public SRTabController() { }

	[CompilerGenerated]
	public void add_ActiveTabChanged(Action<SRTabController, SRTab> value) { }

	public void AddTab(SRTab tab, bool visibleInSidebar = true) { }

	public SRTab get_ActiveTab() { }

	public IList<SRTab> get_Tabs() { }

	private void MakeActive(SRTab tab) { }

	[CompilerGenerated]
	public void remove_ActiveTabChanged(Action<SRTabController, SRTab> value) { }

	public void set_ActiveTab(SRTab value) { }

	private void SortTabs() { }

}

