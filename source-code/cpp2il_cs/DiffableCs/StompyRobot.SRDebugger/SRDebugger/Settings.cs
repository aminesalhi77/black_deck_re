namespace SRDebugger;

[Nullable(0)]
[NullableContext(1)]
public class Settings : ScriptableObject
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<Int32, Boolean> <>9__42_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <set_EntryCode>b__42_0(int p) { }

	}

	[NullableContext(0)]
	internal sealed class KeyboardShortcut
	{
		[SerializeField]
		public ShortcutActions Action; //Field offset: 0x10
		[SerializeField]
		public bool Alt; //Field offset: 0x14
		[SerializeField]
		public bool Control; //Field offset: 0x15
		[SerializeField]
		public KeyCode Key; //Field offset: 0x18
		[SerializeField]
		public bool Shift; //Field offset: 0x1C

		public KeyboardShortcut() { }

	}

	[NullableContext(0)]
	internal enum ShortcutActions
	{
		None = 0,
		OpenSystemInfoTab = 1,
		OpenConsoleTab = 2,
		OpenOptionsTab = 3,
		OpenProfilerTab = 4,
		OpenBugReporterTab = 5,
		ClosePanel = 6,
		OpenPanel = 7,
		TogglePanel = 8,
		ShowBugReportPopover = 9,
		ToggleDockedConsole = 10,
		ToggleDockedProfiler = 11,
	}

	[NullableContext(0)]
	internal enum TriggerBehaviours
	{
		TripleTap = 0,
		TapAndHold = 1,
		DoubleTap = 2,
	}

	[NullableContext(0)]
	internal enum TriggerEnableModes
	{
		Enabled = 0,
		MobileOnly = 1,
		Off = 2,
		DevelopmentBuildsOnly = 3,
	}

	[NullableContext(0)]
	internal enum UIModes
	{
		NewInputSystem = 0,
		LegacyInputSystem = 1,
	}

	internal const string ResourcesName = "Settings"; //Field offset: 0x0
	private static Settings _instance; //Field offset: 0x0
	[CompilerGenerated]
	private PropertyChangedEventHandler PropertyChanged; //Field offset: 0x18
	[SerializeField]
	private bool _isEnabled; //Field offset: 0x20
	[SerializeField]
	private bool _disableWelcomePopup; //Field offset: 0x21
	[SerializeField]
	private UIModes _uiInputMode; //Field offset: 0x24
	[SerializeField]
	private DefaultTabs _defaultTab; //Field offset: 0x28
	[SerializeField]
	private TriggerEnableModes _triggerEnableMode; //Field offset: 0x2C
	[SerializeField]
	private TriggerBehaviours _triggerBehaviour; //Field offset: 0x30
	[SerializeField]
	private bool _errorNotification; //Field offset: 0x34
	[SerializeField]
	private bool _enableKeyboardShortcuts; //Field offset: 0x35
	[SerializeField]
	private KeyboardShortcut[] _keyboardShortcuts; //Field offset: 0x38
	[SerializeField]
	private KeyboardShortcut[] _newKeyboardShortcuts; //Field offset: 0x40
	[SerializeField]
	private bool _keyboardModifierControl; //Field offset: 0x48
	[SerializeField]
	private bool _keyboardModifierAlt; //Field offset: 0x49
	[SerializeField]
	private bool _keyboardModifierShift; //Field offset: 0x4A
	[SerializeField]
	private bool _keyboardEscapeClose; //Field offset: 0x4B
	[SerializeField]
	private bool _enableBackgroundTransparency; //Field offset: 0x4C
	[SerializeField]
	private float _backgroundTransparency; //Field offset: 0x50
	[SerializeField]
	private bool _collapseDuplicateLogEntries; //Field offset: 0x54
	[SerializeField]
	private bool _richTextInConsole; //Field offset: 0x55
	[SerializeField]
	private bool _requireEntryCode; //Field offset: 0x56
	[SerializeField]
	private bool _requireEntryCodeEveryTime; //Field offset: 0x57
	[SerializeField]
	private Int32[] _entryCode; //Field offset: 0x58
	[SerializeField]
	private bool _useDebugCamera; //Field offset: 0x60
	[SerializeField]
	private int _debugLayer; //Field offset: 0x64
	[Range(-100, 100)]
	[SerializeField]
	private float _debugCameraDepth; //Field offset: 0x68
	[SerializeField]
	private string _apiKey; //Field offset: 0x70
	[SerializeField]
	private bool _enableBugReporter; //Field offset: 0x78
	[SerializeField]
	private bool _enableBugReportScreenshot; //Field offset: 0x79
	[SerializeField]
	private DefaultTabs[] _disabledTabs; //Field offset: 0x80
	[SerializeField]
	private PinAlignment _profilerAlignment; //Field offset: 0x88
	[SerializeField]
	private PinAlignment _optionsAlignment; //Field offset: 0x8C
	[SerializeField]
	private ConsoleAlignment _consoleAlignment; //Field offset: 0x90
	[SerializeField]
	private PinAlignment _triggerPosition; //Field offset: 0x94
	[SerializeField]
	private int _maximumConsoleEntries; //Field offset: 0x98
	[SerializeField]
	private bool _enableEventSystemCreation; //Field offset: 0x9C
	[SerializeField]
	private bool _automaticShowCursor; //Field offset: 0x9D
	[SerializeField]
	private float _uiScale; //Field offset: 0xA0
	[SerializeField]
	private bool _unloadOnClose; //Field offset: 0xA4

	public event PropertyChangedEventHandler PropertyChanged
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public string ApiKey
	{
		 get { } //Length: 8
	}

	public bool AutomaticallyShowCursor
	{
		 get { } //Length: 8
	}

	public float BackgroundTransparency
	{
		 get { } //Length: 8
	}

	public bool CollapseDuplicateLogEntries
	{
		 get { } //Length: 8
	}

	public ConsoleAlignment ConsoleAlignment
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public float DebugCameraDepth
	{
		 get { } //Length: 8
	}

	public int DebugLayer
	{
		 get { } //Length: 8
	}

	public DefaultTabs DefaultTab
	{
		 get { } //Length: 8
	}

	public IList<DefaultTabs> DisabledTabs
	{
		 get { } //Length: 8
	}

	public bool EnableBackgroundTransparency
	{
		 get { } //Length: 8
	}

	public bool EnableBugReporter
	{
		 get { } //Length: 8
	}

	public bool EnableBugReportScreenshot
	{
		 get { } //Length: 8
	}

	public bool EnableEventSystemGeneration
	{
		 get { } //Length: 8
		 set { } //Length: 12
	}

	public bool EnableKeyboardShortcuts
	{
		 get { } //Length: 8
	}

	public TriggerEnableModes EnableTrigger
	{
		 get { } //Length: 8
	}

	public IList<Int32> EntryCode
	{
		 get { } //Length: 124
		 set { } //Length: 540
	}

	public bool ErrorNotification
	{
		 get { } //Length: 8
	}

	public static Settings Instance
	{
		 get { } //Length: 172
	}

	public bool IsEnabled
	{
		 get { } //Length: 8
	}

	public bool KeyboardEscapeClose
	{
		 get { } //Length: 8
	}

	public IList<KeyboardShortcut> KeyboardShortcuts
	{
		 get { } //Length: 8
	}

	public int MaximumConsoleEntries
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public PinAlignment OptionsAlignment
	{
		 get { } //Length: 8
	}

	public PinAlignment ProfilerAlignment
	{
		 get { } //Length: 8
	}

	public bool RequireCode
	{
		 get { } //Length: 8
	}

	public bool RequireEntryCodeEveryTime
	{
		 get { } //Length: 8
	}

	public bool RichTextInConsole
	{
		 get { } //Length: 8
	}

	public TriggerBehaviours TriggerBehaviour
	{
		 get { } //Length: 8
	}

	public PinAlignment TriggerPosition
	{
		 get { } //Length: 8
	}

	public UIModes UIInputMode
	{
		 get { } //Length: 8
	}

	public float UIScale
	{
		 get { } //Length: 8
		 set { } //Length: 116
	}

	public bool UnloadOnClose
	{
		 get { } //Length: 8
	}

	public bool UseDebugCamera
	{
		 get { } //Length: 8
	}

	public Settings() { }

	[CompilerGenerated]
	public void add_PropertyChanged(PropertyChangedEventHandler value) { }

	internal static void ClearCache() { }

	public string get_ApiKey() { }

	public bool get_AutomaticallyShowCursor() { }

	public float get_BackgroundTransparency() { }

	public bool get_CollapseDuplicateLogEntries() { }

	public ConsoleAlignment get_ConsoleAlignment() { }

	public float get_DebugCameraDepth() { }

	public int get_DebugLayer() { }

	public DefaultTabs get_DefaultTab() { }

	public IList<DefaultTabs> get_DisabledTabs() { }

	public bool get_EnableBackgroundTransparency() { }

	public bool get_EnableBugReporter() { }

	public bool get_EnableBugReportScreenshot() { }

	public bool get_EnableEventSystemGeneration() { }

	public bool get_EnableKeyboardShortcuts() { }

	public TriggerEnableModes get_EnableTrigger() { }

	public IList<Int32> get_EntryCode() { }

	public bool get_ErrorNotification() { }

	public static Settings get_Instance() { }

	public bool get_IsEnabled() { }

	public bool get_KeyboardEscapeClose() { }

	public IList<KeyboardShortcut> get_KeyboardShortcuts() { }

	public int get_MaximumConsoleEntries() { }

	public PinAlignment get_OptionsAlignment() { }

	public PinAlignment get_ProfilerAlignment() { }

	public bool get_RequireCode() { }

	public bool get_RequireEntryCodeEveryTime() { }

	public bool get_RichTextInConsole() { }

	public TriggerBehaviours get_TriggerBehaviour() { }

	public PinAlignment get_TriggerPosition() { }

	public UIModes get_UIInputMode() { }

	public float get_UIScale() { }

	public bool get_UnloadOnClose() { }

	public bool get_UseDebugCamera() { }

	private static KeyboardShortcut[] GetDefaultKeyboardShortcuts() { }

	internal static Settings GetInstance() { }

	private static Settings GetOrCreateInstance() { }

	private void OnPropertyChanged(string propertyName) { }

	[CompilerGenerated]
	public void remove_PropertyChanged(PropertyChangedEventHandler value) { }

	public void set_ConsoleAlignment(ConsoleAlignment value) { }

	public void set_EnableEventSystemGeneration(bool value) { }

	public void set_EntryCode(IList<Int32> value) { }

	public void set_MaximumConsoleEntries(int value) { }

	public void set_UIScale(float value) { }

	private void UpgradeKeyboardShortcuts() { }

}

