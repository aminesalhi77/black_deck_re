namespace Crosstales.BWF.Manager;

[DisallowMultipleComponent]
[HelpURL("https://www.crosstales.com/media/data/assets/badwordfilter/api/class_crosstales_1_1_b_w_f_1_1_manager_1_1_capitalization_manager.html")]
[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public class CapitalizationManager : BaseManager<CapitalizationManager, CapitalizationFilter>
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass26_0
	{
		[Nullable(0)]
		public CapitalizationManager <>4__this; //Field offset: 0x10
		[Nullable(0)]
		public string text; //Field offset: 0x18
		public bool result; //Field offset: 0x20

		public <>c__DisplayClass26_0() { }

		internal void <containsAsync>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass27_0
	{
		[Nullable(0)]
		public CapitalizationManager <>4__this; //Field offset: 0x10
		[Nullable(0)]
		public string text; //Field offset: 0x18
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public List<String> result; //Field offset: 0x20

		public <>c__DisplayClass27_0() { }

		internal void <getAllAsync>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass28_0
	{
		[Nullable(0)]
		public CapitalizationManager <>4__this; //Field offset: 0x10
		[Nullable(0)]
		public string text; //Field offset: 0x18
		public bool markOnly; //Field offset: 0x20
		[Nullable(0)]
		public string prefix; //Field offset: 0x28
		[Nullable(0)]
		public string postfix; //Field offset: 0x30
		[Nullable(0)]
		public string result; //Field offset: 0x38

		public <>c__DisplayClass28_0() { }

		internal void <replaceAllAsync>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <containsAsync>d__26 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		[Nullable(0)]
		private object <>2__current; //Field offset: 0x18
		[Nullable(0)]
		public CapitalizationManager <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public string text; //Field offset: 0x28
		[Nullable(0)]
		private <>c__DisplayClass26_0 <>8__1; //Field offset: 0x30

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
		public <containsAsync>d__26(int <>1__state) { }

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

	[CompilerGenerated]
	private sealed class <getAllAsync>d__27 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		[Nullable(0)]
		private object <>2__current; //Field offset: 0x18
		[Nullable(0)]
		public CapitalizationManager <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public string text; //Field offset: 0x28
		[Nullable(0)]
		private <>c__DisplayClass27_0 <>8__1; //Field offset: 0x30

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
		public <getAllAsync>d__27(int <>1__state) { }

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

	[CompilerGenerated]
	private sealed class <replaceAllAsync>d__28 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		[Nullable(0)]
		private object <>2__current; //Field offset: 0x18
		[Nullable(0)]
		public CapitalizationManager <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public string text; //Field offset: 0x28
		public bool markOnly; //Field offset: 0x30
		[Nullable(0)]
		public string prefix; //Field offset: 0x38
		[Nullable(0)]
		public string postfix; //Field offset: 0x40
		[Nullable(0)]
		private <>c__DisplayClass28_0 <>8__1; //Field offset: 0x48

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
		public <replaceAllAsync>d__28(int <>1__state) { }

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

	[FormerlySerializedAs("CapitalizationCharsNumber")]
	[Header("Specific Settings")]
	[SerializeField]
	[Tooltip("Defines the number of allowed capital letters in a row. (default: 3).")]
	private int capitalizationCharsNumber; //Field offset: 0x48
	[Header("Events")]
	public OnContainsCompleted OnContainsCompleted; //Field offset: 0x50
	public OnGetAllCompleted OnGetAllCompleted; //Field offset: 0x58
	public OnReplaceAllCompleted OnReplaceAllCompleted; //Field offset: 0x60
	private Thread worker; //Field offset: 0x68

	public int CapitalizationCharsNumber
	{
		 get { } //Length: 28
		 set { } //Length: 40
	}

	protected virtual OnContainsCompleted onContainsCompleted
	{
		 get { } //Length: 8
	}

	protected virtual OnGetAllCompleted onGetAllCompleted
	{
		 get { } //Length: 8
	}

	protected virtual OnReplaceAllCompleted onReplaceAllCompleted
	{
		 get { } //Length: 8
	}

	public CapitalizationManager() { }

	protected virtual void Awake() { }

	public bool Contains(string text) { }

	[IteratorStateMachine(typeof(<containsAsync>d__26))]
	private IEnumerator containsAsync(string text) { }

	public void ContainsAsync(string text) { }

	public int get_CapitalizationCharsNumber() { }

	protected virtual OnContainsCompleted get_onContainsCompleted() { }

	protected virtual OnGetAllCompleted get_onGetAllCompleted() { }

	protected virtual OnReplaceAllCompleted get_onReplaceAllCompleted() { }

	public List<String> GetAll(string text) { }

	[IteratorStateMachine(typeof(<getAllAsync>d__27))]
	private IEnumerator getAllAsync(string text) { }

	public void GetAllAsync(string text) { }

	public void Load() { }

	public string Mark(string text, bool replace = false, string prefix = "<b><color=red>", string postfix = "</color></b>") { }

	protected virtual void OnApplicationQuit() { }

	private void OnValidate() { }

	public string ReplaceAll(string text, bool markOnly = false, string prefix = "", string postfix = "") { }

	[IteratorStateMachine(typeof(<replaceAllAsync>d__28))]
	private IEnumerator replaceAllAsync(string text, bool markOnly = false, string prefix = "", string postfix = "") { }

	public void ReplaceAllAsync(string text, bool markOnly = false, string prefix = "", string postfix = "") { }

	public static void ResetObject() { }

	public void set_CapitalizationCharsNumber(int value) { }

}

