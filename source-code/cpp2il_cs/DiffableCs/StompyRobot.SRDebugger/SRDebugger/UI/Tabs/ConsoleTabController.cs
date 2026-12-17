namespace SRDebugger.UI.Tabs;

[Nullable(0)]
[NullableContext(1)]
public class ConsoleTabController : SRMonoBehaviourEx
{
	[CompilerGenerated]
	private sealed class <FadeCopyButton>d__42 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		[Nullable(0)]
		private object <>2__current; //Field offset: 0x18
		[Nullable(0)]
		public ConsoleTabController <>4__this; //Field offset: 0x20
		private float <startTime>5__2; //Field offset: 0x28
		private float <endTime>5__3; //Field offset: 0x2C

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 8
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 8
		}

		[DebuggerHidden]
		public <FadeCopyButton>d__42(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[NullableContext(0)]
	internal enum CopyToClipboardStates
	{
		Hidden = 0,
		Visible = 1,
		Activated = 2,
	}

	private const int MaxLength = 2600; //Field offset: 0x0
	private static bool _hasWarnedAboutLogHandler; //Field offset: 0x0
	private static bool _hasWarnedAboutLoggingDisabled; //Field offset: 0x1
	private Canvas _consoleCanvas; //Field offset: 0x30
	private bool _isDirty; //Field offset: 0x38
	[Import]
	public IConsoleFilterState FilterState; //Field offset: 0x40
	[RequiredField]
	public ConsoleLogControl ConsoleLogControl; //Field offset: 0x48
	[RequiredField]
	public Toggle PinToggle; //Field offset: 0x50
	[RequiredField]
	public ScrollRect StackTraceScrollRect; //Field offset: 0x58
	[RequiredField]
	public Text StackTraceText; //Field offset: 0x60
	[RequiredField]
	public Toggle ToggleErrors; //Field offset: 0x68
	[RequiredField]
	public Text ToggleErrorsText; //Field offset: 0x70
	[RequiredField]
	public Toggle ToggleInfo; //Field offset: 0x78
	[RequiredField]
	public Text ToggleInfoText; //Field offset: 0x80
	[RequiredField]
	public Toggle ToggleWarnings; //Field offset: 0x88
	[RequiredField]
	public Text ToggleWarningsText; //Field offset: 0x90
	[RequiredField]
	public GameObject CopyToClipboardContainer; //Field offset: 0x98
	[RequiredField]
	public GameObject CopyToClipboardButton; //Field offset: 0xA0
	[RequiredField]
	public GameObject CopyToClipboardMessage; //Field offset: 0xA8
	[RequiredField]
	public CanvasGroup CopyToClipboardMessageCanvasGroup; //Field offset: 0xB0
	[RequiredField]
	public GameObject LoggingIsDisabledCanvasGroup; //Field offset: 0xB8
	[RequiredField]
	public GameObject LogHandlerHasBeenOverridenGroup; //Field offset: 0xC0
	[RequiredField]
	public Toggle FilterToggle; //Field offset: 0xC8
	[RequiredField]
	public InputField FilterField; //Field offset: 0xD0
	[RequiredField]
	public GameObject FilterBarContainer; //Field offset: 0xD8
	private ConsoleEntry _selectedItem; //Field offset: 0xE0
	private Coroutine _fadeButtonCoroutine; //Field offset: 0xE8

	public ConsoleTabController() { }

	[CompilerGenerated]
	private void <Start>b__27_0(bool isOn) { }

	[CompilerGenerated]
	private void <Start>b__27_1(bool isOn) { }

	[CompilerGenerated]
	private void <Start>b__27_2(bool isOn) { }

	public void Clear() { }

	private void ConsoleLogSelectedItemChanged(object item) { }

	private void ConsoleOnUpdated(IConsoleService console) { }

	public void CopyToClipboard() { }

	[IteratorStateMachine(typeof(<FadeCopyButton>d__42))]
	private IEnumerator FadeCopyButton() { }

	private void FilterToggleValueChanged(bool isOn) { }

	private void FilterValueChanged(string filterText) { }

	public void LoggingDisableCloseAndIgnorePressed() { }

	public void LoggingDisableReenablePressed() { }

	public void LogHandlerHasBeenOverridenOkayButtonPress() { }

	protected virtual void OnDestroy() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	private void OnFilterStateChange(LogType logtype, bool newstate) { }

	private void PanelOnVisibilityChanged(IDebugPanelService debugPanelService, bool b) { }

	private void PinToggleValueChanged(bool isOn) { }

	private void PopulateStackTraceArea(ConsoleEntry entry) { }

	private void Refresh() { }

	private void SetCopyToClipboardButtonState(CopyToClipboardStates state) { }

	protected virtual void Start() { }

	private void StopAnimations() { }

	protected virtual void Update() { }

}

