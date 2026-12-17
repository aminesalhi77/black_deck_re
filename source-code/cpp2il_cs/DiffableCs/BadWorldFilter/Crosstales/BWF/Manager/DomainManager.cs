namespace Crosstales.BWF.Manager;

[DisallowMultipleComponent]
[HelpURL("https://www.crosstales.com/media/data/assets/badwordfilter/api/class_crosstales_1_1_b_w_f_1_1_manager_1_1_domain_manager.html")]
[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public class DomainManager : BaseManager<DomainManager, DomainFilter>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<Source, Int32> <>9__15_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal int <get_TotalRegexCount>b__15_0(Source src) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass34_0
	{
		[Nullable(0)]
		public DomainManager <>4__this; //Field offset: 0x10
		[Nullable(0)]
		public string text; //Field offset: 0x18
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public String[] sourceNames; //Field offset: 0x20
		public bool result; //Field offset: 0x28

		public <>c__DisplayClass34_0() { }

		internal void <containsAsync>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass35_0
	{
		[Nullable(0)]
		public DomainManager <>4__this; //Field offset: 0x10
		[Nullable(0)]
		public string text; //Field offset: 0x18
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public String[] sourceNames; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public List<String> result; //Field offset: 0x28

		public <>c__DisplayClass35_0() { }

		internal void <getAllAsync>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass36_0
	{
		[Nullable(0)]
		public DomainManager <>4__this; //Field offset: 0x10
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

		public <>c__DisplayClass36_0() { }

		internal void <replaceAllAsync>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <containsAsync>d__34 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		[Nullable(0)]
		private object <>2__current; //Field offset: 0x18
		[Nullable(0)]
		public DomainManager <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public string text; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public String[] sourceNames; //Field offset: 0x30
		[Nullable(0)]
		private <>c__DisplayClass34_0 <>8__1; //Field offset: 0x38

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
		public <containsAsync>d__34(int <>1__state) { }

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
	private sealed class <getAllAsync>d__35 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		[Nullable(0)]
		private object <>2__current; //Field offset: 0x18
		[Nullable(0)]
		public DomainManager <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public string text; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public String[] sourceNames; //Field offset: 0x30
		[Nullable(0)]
		private <>c__DisplayClass35_0 <>8__1; //Field offset: 0x38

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
		public <getAllAsync>d__35(int <>1__state) { }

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
	private sealed class <replaceAllAsync>d__36 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		[Nullable(0)]
		private object <>2__current; //Field offset: 0x18
		[Nullable(0)]
		public DomainManager <>4__this; //Field offset: 0x20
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
		private <>c__DisplayClass36_0 <>8__1; //Field offset: 0x50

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
		public <replaceAllAsync>d__36(int <>1__state) { }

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
	[Tooltip("Replace characters for domains (default: *).")]
	private string replaceChars; //Field offset: 0x48
	[FormerlySerializedAs("DomainProvider")]
	[Header("Domain Providers")]
	[SerializeField]
	[Tooltip("List of all domain providers.")]
	private List<DomainProvider> domainProvider; //Field offset: 0x50
	[Header("Events")]
	public OnContainsCompleted OnContainsCompleted; //Field offset: 0x58
	public OnGetAllCompleted OnGetAllCompleted; //Field offset: 0x60
	public OnReplaceAllCompleted OnReplaceAllCompleted; //Field offset: 0x68
	private Thread worker; //Field offset: 0x70

	public List<DomainProvider> DomainProvider
	{
		 get { } //Length: 8
		 set { } //Length: 8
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

	public string ReplaceChars
	{
		 get { } //Length: 28
		 set { } //Length: 56
	}

	public List<Source> Sources
	{
		 get { } //Length: 24
	}

	public int TotalRegexCount
	{
		 get { } //Length: 280
	}

	public DomainManager() { }

	protected virtual void Awake() { }

	public bool Contains(string text, String[] sourceNames) { }

	[IteratorStateMachine(typeof(<containsAsync>d__34))]
	private IEnumerator containsAsync(string text, String[] sourceNames) { }

	public void ContainsAsync(string text, String[] sourceNames) { }

	public List<DomainProvider> get_DomainProvider() { }

	protected virtual OnContainsCompleted get_onContainsCompleted() { }

	protected virtual OnGetAllCompleted get_onGetAllCompleted() { }

	protected virtual OnReplaceAllCompleted get_onReplaceAllCompleted() { }

	public string get_ReplaceChars() { }

	public List<Source> get_Sources() { }

	public int get_TotalRegexCount() { }

	public List<String> GetAll(string text, String[] sourceNames) { }

	[IteratorStateMachine(typeof(<getAllAsync>d__35))]
	private IEnumerator getAllAsync(string text, String[] sourceNames) { }

	public void GetAllAsync(string text, String[] sourceNames) { }

	public void Load() { }

	public string Mark(string text, bool replace = false, string prefix = "<b><color=red>", string postfix = "</color></b>", String[] sourceNames) { }

	protected virtual void OnApplicationQuit() { }

	private void OnValidate() { }

	public string ReplaceAll(string text, bool markOnly = false, string prefix = "", string postfix = "", String[] sourceNames) { }

	[IteratorStateMachine(typeof(<replaceAllAsync>d__36))]
	private IEnumerator replaceAllAsync(string text, bool markOnly = false, string prefix = "", string postfix = "", String[] sourceNames) { }

	public void ReplaceAllAsync(string text, bool markOnly = false, string prefix = "", string postfix = "", String[] sourceNames) { }

	public static void ResetObject() { }

	public void set_DomainProvider(List<DomainProvider> value) { }

	public void set_ReplaceChars(string value) { }

}

