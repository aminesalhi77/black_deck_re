namespace SRDebugger.UI.Controls;

[Nullable(0)]
[NullableContext(1)]
public class ConsoleLogControl : SRMonoBehaviourEx
{
	[CompilerGenerated]
	private sealed class <ScrollToBottom>d__26 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		[Nullable(0)]
		private object <>2__current; //Field offset: 0x18
		[Nullable(0)]
		public ConsoleLogControl <>4__this; //Field offset: 0x20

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
		public <ScrollToBottom>d__26(int <>1__state) { }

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

	[RequiredField]
	[SerializeField]
	private VirtualVerticalLayoutGroup _consoleScrollLayoutGroup; //Field offset: 0x30
	[RequiredField]
	[SerializeField]
	private ScrollRect _consoleScrollRect; //Field offset: 0x38
	private bool _isDirty; //Field offset: 0x40
	private Nullable<Vector2> _scrollPosition; //Field offset: 0x44
	private bool _showErrors; //Field offset: 0x50
	private bool _showInfo; //Field offset: 0x51
	private bool _showWarnings; //Field offset: 0x52
	public Action<ConsoleEntry> SelectedItemChanged; //Field offset: 0x58
	private string _filter; //Field offset: 0x60

	public bool EnableSelection
	{
		 get { } //Length: 28
		 set { } //Length: 32
	}

	public string Filter
	{
		 get { } //Length: 8
		 set { } //Length: 72
	}

	public bool ShowErrors
	{
		 get { } //Length: 8
		 set { } //Length: 20
	}

	public bool ShowInfo
	{
		 get { } //Length: 8
		 set { } //Length: 20
	}

	public bool ShowWarnings
	{
		 get { } //Length: 8
		 set { } //Length: 20
	}

	public ConsoleLogControl() { }

	protected virtual void Awake() { }

	private void ConsoleOnUpdated(IConsoleService console) { }

	public bool get_EnableSelection() { }

	public string get_Filter() { }

	public bool get_ShowErrors() { }

	public bool get_ShowInfo() { }

	public bool get_ShowWarnings() { }

	protected virtual void OnDestroy() { }

	private void OnSelectedItemChanged(object arg0) { }

	private void Refresh() { }

	[IteratorStateMachine(typeof(<ScrollToBottom>d__26))]
	private IEnumerator ScrollToBottom() { }

	public void set_EnableSelection(bool value) { }

	public void set_Filter(string value) { }

	public void set_ShowErrors(bool value) { }

	public void set_ShowInfo(bool value) { }

	public void set_ShowWarnings(bool value) { }

	private void SetIsDirty() { }

	protected virtual void Start() { }

	protected virtual void Update() { }

}

