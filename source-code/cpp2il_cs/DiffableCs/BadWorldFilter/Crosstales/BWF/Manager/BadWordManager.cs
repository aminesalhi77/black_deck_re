namespace Crosstales.BWF.Manager;

[DisallowMultipleComponent]
[HelpURL("https://www.crosstales.com/media/data/assets/badwordfilter/api/class_crosstales_1_1_b_w_f_1_1_manager_1_1_bad_word_manager.html")]
[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public class BadWordManager : BaseManager<BadWordManager, BadWordFilter>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<Source, Int32> <>9__31_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal int <get_TotalRegexCount>b__31_0(Source src) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass50_0
	{
		[Nullable(0)]
		public BadWordManager <>4__this; //Field offset: 0x10
		[Nullable(0)]
		public string text; //Field offset: 0x18
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public String[] sourceNames; //Field offset: 0x20
		public bool result; //Field offset: 0x28

		public <>c__DisplayClass50_0() { }

		internal void <containsAsync>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass51_0
	{
		[Nullable(0)]
		public BadWordManager <>4__this; //Field offset: 0x10
		[Nullable(0)]
		public string text; //Field offset: 0x18
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public String[] sourceNames; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public List<String> result; //Field offset: 0x28

		public <>c__DisplayClass51_0() { }

		internal void <getAllAsync>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass52_0
	{
		[Nullable(0)]
		public BadWordManager <>4__this; //Field offset: 0x10
		[Nullable(0)]
		public string text; //Field offset: 0x18
		public bool markOnly; //Field offset: 0x20
		[Nullable(0)]
		public string prefix; //Field offset: 0x28
		[Nullable(0)]
		public string postfix; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public String[] sourceNames; //Field offset: 0x38
		[Nullable(0)]
		public string result; //Field offset: 0x40

		public <>c__DisplayClass52_0() { }

		internal void <replaceAllAsync>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <containsAsync>d__50 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		[Nullable(0)]
		private object <>2__current; //Field offset: 0x18
		[Nullable(0)]
		public BadWordManager <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public string text; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public String[] sourceNames; //Field offset: 0x30
		[Nullable(0)]
		private <>c__DisplayClass50_0 <>8__1; //Field offset: 0x38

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
		public <containsAsync>d__50(int <>1__state) { }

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
	private sealed class <getAllAsync>d__51 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		[Nullable(0)]
		private object <>2__current; //Field offset: 0x18
		[Nullable(0)]
		public BadWordManager <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public string text; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public String[] sourceNames; //Field offset: 0x30
		[Nullable(0)]
		private <>c__DisplayClass51_0 <>8__1; //Field offset: 0x38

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
		public <getAllAsync>d__51(int <>1__state) { }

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
	private sealed class <replaceAllAsync>d__52 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		[Nullable(0)]
		private object <>2__current; //Field offset: 0x18
		[Nullable(0)]
		public BadWordManager <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public string text; //Field offset: 0x28
		public bool markOnly; //Field offset: 0x30
		[Nullable(0)]
		public string prefix; //Field offset: 0x38
		[Nullable(0)]
		public string postfix; //Field offset: 0x40
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public String[] sourceNames; //Field offset: 0x48
		[Nullable(0)]
		private <>c__DisplayClass52_0 <>8__1; //Field offset: 0x50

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
		public <replaceAllAsync>d__52(int <>1__state) { }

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

	[FormerlySerializedAs("ReplaceChars")]
	[Header("Specific Settings")]
	[SerializeField]
	[Tooltip("Replace characters for bad words (default: *).")]
	private string replaceChars; //Field offset: 0x48
	[SerializeField]
	[Tooltip("Replace mode operations on the input string (default: Default).")]
	private ReplaceMode mode; //Field offset: 0x50
	[SerializeField]
	[Tooltip("Remove unnecessary spaces between letters in the input string (default: false).")]
	private bool removeSpaces; //Field offset: 0x54
	[FormerlySerializedAs("SimpleCheck")]
	[SerializeField]
	[Tooltip("Use simple detection algorithm. This is the way to check for Chinese, Japanese, Korean and Thai bad words (default: false).")]
	private bool simpleCheck; //Field offset: 0x55
	[FormerlySerializedAs("BadWordProviderLTR")]
	[Header("Bad Word Providers")]
	[SerializeField]
	[Tooltip("List of all left-to-right providers.")]
	private List<BadWordProvider> badWordProviderLTR; //Field offset: 0x58
	[FormerlySerializedAs("BadWordProviderRTL")]
	[SerializeField]
	[Tooltip("List of all right-to-left providers.")]
	private List<BadWordProvider> badWordProviderRTL; //Field offset: 0x60
	[Header("Events")]
	public OnContainsCompleted OnContainsCompleted; //Field offset: 0x68
	public OnGetAllCompleted OnGetAllCompleted; //Field offset: 0x70
	public OnReplaceAllCompleted OnReplaceAllCompleted; //Field offset: 0x78
	private Thread worker; //Field offset: 0x80

	public List<BadWordProvider> BadWordProviderLTR
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public List<BadWordProvider> BadWordProviderRTL
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public ReplaceMode Mode
	{
		 get { } //Length: 28
		 set { } //Length: 32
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

	public bool RemoveSpaces
	{
		 get { } //Length: 28
		 set { } //Length: 36
	}

	public string ReplaceChars
	{
		 get { } //Length: 28
		 set { } //Length: 56
	}

	public bool SimpleCheck
	{
		 get { } //Length: 28
		 set { } //Length: 36
	}

	public List<Source> Sources
	{
		 get { } //Length: 24
	}

	public int TotalRegexCount
	{
		 get { } //Length: 280
	}

	public BadWordManager() { }

	protected virtual void Awake() { }

	public bool Contains(string text, String[] sourceNames) { }

	[IteratorStateMachine(typeof(<containsAsync>d__50))]
	private IEnumerator containsAsync(string text, String[] sourceNames) { }

	public void ContainsAsync(string text, String[] sourceNames) { }

	public List<BadWordProvider> get_BadWordProviderLTR() { }

	public List<BadWordProvider> get_BadWordProviderRTL() { }

	public ReplaceMode get_Mode() { }

	protected virtual OnContainsCompleted get_onContainsCompleted() { }

	protected virtual OnGetAllCompleted get_onGetAllCompleted() { }

	protected virtual OnReplaceAllCompleted get_onReplaceAllCompleted() { }

	public bool get_RemoveSpaces() { }

	public string get_ReplaceChars() { }

	public bool get_SimpleCheck() { }

	public List<Source> get_Sources() { }

	public int get_TotalRegexCount() { }

	public List<String> GetAll(string text, String[] sourceNames) { }

	[IteratorStateMachine(typeof(<getAllAsync>d__51))]
	private IEnumerator getAllAsync(string text, String[] sourceNames) { }

	public void GetAllAsync(string text, String[] sourceNames) { }

	public void Load() { }

	public string Mark(string text, bool replace = false, string prefix = "<b><color=red>", string postfix = "</color></b>", String[] sourceNames) { }

	protected virtual void OnApplicationQuit() { }

	private void OnValidate() { }

	public string ReplaceAll(string text, bool markOnly = false, string prefix = "", string postfix = "", String[] sourceNames) { }

	[IteratorStateMachine(typeof(<replaceAllAsync>d__52))]
	private IEnumerator replaceAllAsync(string text, bool markOnly = false, string prefix = "", string postfix = "", String[] sourceNames) { }

	public void ReplaceAllAsync(string text, bool markOnly = false, string prefix = "", string postfix = "", String[] sourceNames) { }

	public static void ResetObject() { }

	public void set_BadWordProviderLTR(List<BadWordProvider> value) { }

	public void set_BadWordProviderRTL(List<BadWordProvider> value) { }

	public void set_Mode(ReplaceMode value) { }

	public void set_RemoveSpaces(bool value) { }

	public void set_ReplaceChars(string value) { }

	public void set_SimpleCheck(bool value) { }

}

