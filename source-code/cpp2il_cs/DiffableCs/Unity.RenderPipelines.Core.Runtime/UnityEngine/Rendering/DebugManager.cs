namespace UnityEngine.Rendering;

[Nullable(0)]
[NullableContext(1)]
public sealed class DebugManager
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Action<Boolean> <>9__48_0; //Field offset: 0x8
		[Nullable(0)]
		public static Action <>9__48_1; //Field offset: 0x10
		[Nullable(0)]
		public static Func<Widget, Int32> <>9__59_0; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal DebugManager <.cctor>b__94_0() { }

		internal void <.ctor>b__48_0(bool <p0>) { }

		internal void <.ctor>b__48_1() { }

		[NullableContext(0)]
		internal int <TogglePersistent>b__59_0(Widget w) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass66_0
	{
		[Nullable(0)]
		public string displayName; //Field offset: 0x10

		public <>c__DisplayClass66_0() { }

		internal bool <FindPanelIndex>b__0(Panel p) { }

	}

	[NullableContext(0)]
	internal enum UIMode
	{
		EditorMode = 0,
		RuntimeMode = 1,
	}

	[NullableContext(0)]
	private class UIState
	{
		public UIMode mode; //Field offset: 0x10
		[SerializeField]
		private bool m_Open; //Field offset: 0x14

		public bool open
		{
			 get { } //Length: 8
			 set { } //Length: 148
		}

		public UIState() { }

		public bool get_open() { }

		public void set_open(bool value) { }

	}

	private const string kEnableDebugBtn1 = "Enable Debug Button 1"; //Field offset: 0x0
	private const string kEnableDebugBtn2 = "Enable Debug Button 2"; //Field offset: 0x0
	private const string kDebugPreviousBtn = "Debug Previous"; //Field offset: 0x0
	private const string kDebugNextBtn = "Debug Next"; //Field offset: 0x0
	private const string kValidateBtn = "Debug Validate"; //Field offset: 0x0
	private const string kPersistentBtn = "Debug Persistent"; //Field offset: 0x0
	private const string kDPadVertical = "Debug Vertical"; //Field offset: 0x0
	private const string kDPadHorizontal = "Debug Horizontal"; //Field offset: 0x0
	private const string kMultiplierBtn = "Debug Multiplier"; //Field offset: 0x0
	private const string kResetBtn = "Debug Reset"; //Field offset: 0x0
	private const string kEnableDebug = "Enable Debug"; //Field offset: 0x0
	private static readonly Lazy<DebugManager> s_Instance; //Field offset: 0x0
	[CompilerGenerated]
	private static Action<UIMode, Boolean> windowStateChanged; //Field offset: 0x8
	private DebugActionDesc[] m_DebugActions; //Field offset: 0x10
	private DebugActionState[] m_DebugActionStates; //Field offset: 0x18
	private ReadOnlyCollection<Panel> m_ReadOnlyPanels; //Field offset: 0x20
	private readonly List<Panel> m_Panels; //Field offset: 0x28
	[CompilerGenerated]
	private Action<Boolean> onDisplayRuntimeUIChanged; //Field offset: 0x30
	[CompilerGenerated]
	private Action onSetDirty; //Field offset: 0x38
	[CompilerGenerated]
	private Action resetData; //Field offset: 0x40
	public bool refreshEditorRequested; //Field offset: 0x48
	private Nullable<Int32> m_RequestedPanelIndex; //Field offset: 0x4C
	private GameObject m_Root; //Field offset: 0x58
	private DebugUIHandlerCanvas m_RootUICanvas; //Field offset: 0x60
	private GameObject m_PersistentRoot; //Field offset: 0x68
	private DebugUIHandlerPersistentCanvas m_RootUIPersistentCanvas; //Field offset: 0x70
	private UIState editorUIState; //Field offset: 0x78
	private bool m_EnableRuntimeUI; //Field offset: 0x80
	private UIState runtimeUIState; //Field offset: 0x88

	public event Action<Boolean> onDisplayRuntimeUIChanged
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public event Action onSetDirty
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	private event Action resetData
	{
		[CompilerGenerated]
		private add { } //Length: 156
		[CompilerGenerated]
		private remove { } //Length: 156
	}

	public static event Action<UIMode, Boolean> windowStateChanged
	{
		[CompilerGenerated]
		 add { } //Length: 244
		[CompilerGenerated]
		 remove { } //Length: 244
	}

	public bool displayEditorUI
	{
		 get { } //Length: 28
		 set { } //Length: 28
	}

	public bool displayPersistentRuntimeUI
	{
		 get { } //Length: 136
		 set { } //Length: 156
	}

	public bool displayRuntimeUI
	{
		 get { } //Length: 136
		 set { } //Length: 700
	}

	public bool enableRuntimeUI
	{
		 get { } //Length: 8
		 set { } //Length: 36
	}

	public static DebugManager instance
	{
		 get { } //Length: 120
	}

	public bool isAnyDebugUIActive
	{
		 get { } //Length: 40
	}

	public ReadOnlyCollection<Panel> panels
	{
		 get { } //Length: 36
	}

	private static DebugManager() { }

	private DebugManager() { }

	[CompilerGenerated]
	public void add_onDisplayRuntimeUIChanged(Action<Boolean> value) { }

	[CompilerGenerated]
	public void add_onSetDirty(Action value) { }

	[CompilerGenerated]
	private void add_resetData(Action value) { }

	[CompilerGenerated]
	public static void add_windowStateChanged(Action<UIMode, Boolean> value) { }

	private void AddAction(DebugAction action, DebugActionDesc desc) { }

	internal void ChangeSelection(DebugUIHandlerWidget widget, bool fromNext) { }

	internal void EnableInputActions() { }

	private void EnsurePersistentCanvas() { }

	public int FindPanelIndex(string displayName) { }

	public bool get_displayEditorUI() { }

	public bool get_displayPersistentRuntimeUI() { }

	public bool get_displayRuntimeUI() { }

	public bool get_enableRuntimeUI() { }

	public static DebugManager get_instance() { }

	public bool get_isAnyDebugUIActive() { }

	public ReadOnlyCollection<Panel> get_panels() { }

	internal float GetAction(DebugAction action) { }

	internal bool GetActionReleaseScrollTarget() { }

	internal bool GetActionToggleDebugMenuWithTouch() { }

	public Widget GetItem(string queryPath) { }

	private Widget GetItem(string queryPath, IContainer container) { }

	public Widget[] GetItems(Flags flags) { }

	internal Widget[] GetItemsFromContainer(Flags flags, IContainer container) { }

	public Panel GetPanel(string displayName, bool createIfNull = false, int groupIndex = 0, bool overrideIfExist = false) { }

	internal Nullable<Int32> GetRequestedEditorWindowPanelIndex() { }

	public int GetState() { }

	private void OnPanelDirty(Panel panel) { }

	public string PanelDiplayName(int panelIndex) { }

	public int PanelIndex(string displayName) { }

	public void ReDrawOnScreenDebug() { }

	public void RefreshEditor() { }

	private void RegisterActions() { }

	public void RegisterData(IDebugData data) { }

	private void RegisterInputs() { }

	internal void RegisterRootCanvas(DebugUIHandlerCanvas root) { }

	[CompilerGenerated]
	public void remove_onDisplayRuntimeUIChanged(Action<Boolean> value) { }

	[CompilerGenerated]
	public void remove_onSetDirty(Action value) { }

	[CompilerGenerated]
	private void remove_resetData(Action value) { }

	[CompilerGenerated]
	public static void remove_windowStateChanged(Action<UIMode, Boolean> value) { }

	public void RemovePanel(string displayName) { }

	public void RemovePanel(Panel panel) { }

	public void RequestEditorWindowPanelIndex(int index) { }

	public void Reset() { }

	private void SampleAction(int actionIndex) { }

	public void set_displayEditorUI(bool value) { }

	public void set_displayPersistentRuntimeUI(bool value) { }

	public void set_displayRuntimeUI(bool value) { }

	public void set_enableRuntimeUI(bool value) { }

	internal void SetScrollTarget(DebugUIHandlerWidget widget) { }

	[Obsolete("Use DebugManager.instance.displayEditorUI.open property instead. #from(23.1)")]
	public void ToggleEditorUI(bool open) { }

	internal void TogglePersistent(Widget widget, Nullable<Int32> forceTupleIndex = null) { }

	public void UnregisterData(IDebugData data) { }

	private void UpdateAction(int actionIndex) { }

	internal void UpdateActions() { }

	private void UpdateReadOnlyCollection() { }

}

