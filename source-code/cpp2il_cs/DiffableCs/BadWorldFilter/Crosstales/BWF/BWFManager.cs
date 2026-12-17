namespace Crosstales.BWF;

[ExecuteInEditMode]
[HelpURL("https://www.crosstales.com/media/data/assets/badwordfilter/api/class_crosstales_1_1_b_w_f_1_1_b_w_f_manager.html")]
[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class BWFManager : Singleton<BWFManager>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<Source, Int32> <>9__7_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<Source, String> <>9__28_0; //Field offset: 0x10
		[Nullable(0)]
		public static Func<String, Boolean> <>9__37_0; //Field offset: 0x18
		[Nullable(0)]
		public static Func<String, String> <>9__44_0; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal int <get_TotalRegexCount>b__7_0(Source src) { }

		[NullableContext(0)]
		internal string <getAll>b__44_0(string x) { }

		[NullableContext(0)]
		internal bool <Mark>b__37_0(string unwantedWord) { }

		[NullableContext(0)]
		internal string <Sources>b__28_0(Source x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass37_0
	{
		[Nullable(0)]
		public string _prefix; //Field offset: 0x10
		[Nullable(0)]
		public string _postfix; //Field offset: 0x18

		public <>c__DisplayClass37_0() { }

		[NullableContext(0)]
		internal string <Mark>b__1(string current, string unwantedWord) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass40_0
	{
		[Nullable(0)]
		public string text; //Field offset: 0x10
		public ManagerMask mask; //Field offset: 0x18
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public String[] sourceNames; //Field offset: 0x20
		public bool result; //Field offset: 0x28

		public <>c__DisplayClass40_0() { }

		internal void <containsAsync>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass41_0
	{
		[Nullable(0)]
		public string text; //Field offset: 0x10
		public ManagerMask mask; //Field offset: 0x18
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public String[] sourceNames; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public List<String> result; //Field offset: 0x28

		public <>c__DisplayClass41_0() { }

		internal void <getAllAsync>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass42_0
	{
		[Nullable(0)]
		public string text; //Field offset: 0x10
		public ManagerMask mask; //Field offset: 0x18
		public bool markOnly; //Field offset: 0x1C
		[Nullable(0)]
		public string prefix; //Field offset: 0x20
		[Nullable(0)]
		public string postfix; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public String[] sourceNames; //Field offset: 0x30
		[Nullable(0)]
		public string result; //Field offset: 0x38

		public <>c__DisplayClass42_0() { }

		internal void <replaceAllAsync>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <containsAsync>d__40 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		[Nullable(0)]
		private object <>2__current; //Field offset: 0x18
		[Nullable(0)]
		public string text; //Field offset: 0x20
		public ManagerMask mask; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public String[] sourceNames; //Field offset: 0x30
		[Nullable(0)]
		public BWFManager <>4__this; //Field offset: 0x38
		[Nullable(0)]
		private <>c__DisplayClass40_0 <>8__1; //Field offset: 0x40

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
		public <containsAsync>d__40(int <>1__state) { }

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
	private sealed class <getAllAsync>d__41 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		[Nullable(0)]
		private object <>2__current; //Field offset: 0x18
		[Nullable(0)]
		public string text; //Field offset: 0x20
		public ManagerMask mask; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public String[] sourceNames; //Field offset: 0x30
		[Nullable(0)]
		public BWFManager <>4__this; //Field offset: 0x38
		[Nullable(0)]
		private <>c__DisplayClass41_0 <>8__1; //Field offset: 0x40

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
		public <getAllAsync>d__41(int <>1__state) { }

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
	private sealed class <replaceAllAsync>d__42 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		[Nullable(0)]
		private object <>2__current; //Field offset: 0x18
		[Nullable(0)]
		public string text; //Field offset: 0x20
		public ManagerMask mask; //Field offset: 0x28
		public bool markOnly; //Field offset: 0x2C
		[Nullable(0)]
		public string prefix; //Field offset: 0x30
		[Nullable(0)]
		public string postfix; //Field offset: 0x38
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public String[] sourceNames; //Field offset: 0x40
		[Nullable(0)]
		public BWFManager <>4__this; //Field offset: 0x48
		[Nullable(0)]
		private <>c__DisplayClass42_0 <>8__1; //Field offset: 0x50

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
		public <replaceAllAsync>d__42(int <>1__state) { }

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
	internal sealed class BWFReady : MulticastDelegate
	{

		public BWFReady(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(AsyncCallback callback, object object) { }

		public override void EndInvoke(IAsyncResult result) { }

		public override void Invoke() { }

	}

	[Tooltip("Disables the ordering of the 'GetAll'-method (prevent possible memory garbage).")]
	public bool DisableOrdering; //Field offset: 0x21
	private bool sentReady; //Field offset: 0x22
	private Thread worker; //Field offset: 0x28
	private readonly List<String> getAllResult; //Field offset: 0x30
	[Header("Events")]
	public OnReady OnReady; //Field offset: 0x38
	public OnContainsCompleted OnContainsCompleted; //Field offset: 0x40
	public OnGetAllCompleted OnGetAllCompleted; //Field offset: 0x48
	public OnReplaceAllCompleted OnReplaceAllCompleted; //Field offset: 0x50
	[CompilerGenerated]
	private BWFReady OnBWFReady; //Field offset: 0x58
	[CompilerGenerated]
	private ContainsComplete OnContainsComplete; //Field offset: 0x60
	[CompilerGenerated]
	private GetAllComplete OnGetAllComplete; //Field offset: 0x68
	[CompilerGenerated]
	private ReplaceAllComplete OnReplaceAllComplete; //Field offset: 0x70

	public event BWFReady OnBWFReady
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public event ContainsComplete OnContainsComplete
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public event GetAllComplete OnGetAllComplete
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public event ReplaceAllComplete OnReplaceAllComplete
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public bool isReady
	{
		 get { } //Length: 756
	}

	public int TotalRegexCount
	{
		 get { } //Length: 264
	}

	public BWFManager() { }

	[CompilerGenerated]
	public void add_OnBWFReady(BWFReady value) { }

	[CompilerGenerated]
	public void add_OnContainsComplete(ContainsComplete value) { }

	[CompilerGenerated]
	public void add_OnGetAllComplete(GetAllComplete value) { }

	[CompilerGenerated]
	public void add_OnReplaceAllComplete(ReplaceAllComplete value) { }

	private static void contains(out bool result, string text, ManagerMask mask = 1, String[] sourceNames) { }

	public bool Contains(string text, ManagerMask mask = 1, String[] sourceNames) { }

	[IteratorStateMachine(typeof(<containsAsync>d__40))]
	private IEnumerator containsAsync(string text, ManagerMask mask = 1, String[] sourceNames) { }

	public void ContainsAsync(string text, ManagerMask mask = 1, String[] sourceNames) { }

	public bool get_isReady() { }

	public int get_TotalRegexCount() { }

	private static void getAll(out List<String>& result, string text, ManagerMask mask = 1, String[] sourceNames) { }

	public List<String> GetAll(string text, ManagerMask mask = 1, String[] sourceNames) { }

	[IteratorStateMachine(typeof(<getAllAsync>d__41))]
	private IEnumerator getAllAsync(string text, ManagerMask mask = 1, String[] sourceNames) { }

	public void GetAllAsync(string text, ManagerMask mask = 1, String[] sourceNames) { }

	public void Load(ManagerMask mask = 1) { }

	public string Mark(string text, bool replace = false, string prefix = "<b><color=red>", string postfix = "</color></b>", ManagerMask mask = 1, String[] sourceNames) { }

	public string Mark(string text, List<String> unwantedWords, string prefix = "<b><color=red>", string postfix = "</color></b>") { }

	protected virtual void OnApplicationQuit() { }

	private void onBWFReady() { }

	private void onContainsComplete(string text, bool result) { }

	private void onGetAllComplete(string text, List<String> badWords) { }

	private void onReplaceAllComplete(string originalText, string cleanText) { }

	[CompilerGenerated]
	public void remove_OnBWFReady(BWFReady value) { }

	[CompilerGenerated]
	public void remove_OnContainsComplete(ContainsComplete value) { }

	[CompilerGenerated]
	public void remove_OnGetAllComplete(GetAllComplete value) { }

	[CompilerGenerated]
	public void remove_OnReplaceAllComplete(ReplaceAllComplete value) { }

	private static void replaceAll(out string result, string text, ManagerMask mask = 1, bool markOnly = false, string prefix = "", string postfix = "", String[] sourceNames) { }

	public string ReplaceAll(string text, ManagerMask mask, bool markOnly, string prefix, string postfix, String[] sourceNames) { }

	public string ReplaceAll(string text, ManagerMask mask = 1, String[] sourceNames) { }

	[IteratorStateMachine(typeof(<replaceAllAsync>d__42))]
	private IEnumerator replaceAllAsync(string text, ManagerMask mask = 1, bool markOnly = false, string prefix = "", string postfix = "", String[] sourceNames) { }

	public void ReplaceAllAsync(string text, ManagerMask mask, bool markOnly, string prefix, string postfix, String[] sourceNames) { }

	public void ReplaceAllAsync(string text, ManagerMask mask = 1, String[] sourceNames) { }

	public List<Source> Sources(ManagerMask mask = 1) { }

	public string Unmark(string text, string prefix = "<b><color=red>", string postfix = "</color></b>") { }

	private void Update() { }

}

