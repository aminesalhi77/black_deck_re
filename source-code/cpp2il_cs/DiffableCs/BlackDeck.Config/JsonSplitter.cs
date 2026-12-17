//Type is in global namespace

[Nullable(0)]
[NullableContext(1)]
public class JsonSplitter
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<KeyValuePair`2<String, String>, KeyValuePair`2<String, String>> <>9__4_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<JToken, Boolean> <>9__10_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <PreserveExternalRefs>b__10_0(JToken item) { }

		[NullableContext(0)]
		internal KeyValuePair<String, String> <SplitJson>b__4_0(KeyValuePair<String, String> x) { }

	}

	[CompilerGenerated]
	private sealed class <CollectRefs>d__12 : IEnumerable<String>, IEnumerable, IEnumerator<String>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private string <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		[Nullable(0)]
		private JToken token; //Field offset: 0x28
		[Nullable(0)]
		public JToken <>3__token; //Field offset: 0x30
		[Nullable(0)]
		public JsonSplitter <>4__this; //Field offset: 0x38
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private IEnumerator<JProperty> <>7__wrap1; //Field offset: 0x40
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private IEnumerator<String> <>7__wrap2; //Field offset: 0x48
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private IEnumerator<JToken> <>7__wrap3; //Field offset: 0x50

		private override string System.Collections.Generic.IEnumerator<System.String>.Current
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
		public <CollectRefs>d__12(int <>1__state) { }

		private void <>m__Finally1() { }

		private void <>m__Finally2() { }

		private void <>m__Finally3() { }

		private void <>m__Finally4() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<String> System.Collections.Generic.IEnumerable<System.String>.GetEnumerator() { }

		[DebuggerHidden]
		private override string System.Collections.Generic.IEnumerator<System.String>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private readonly String[] _idFields; //Field offset: 0x10
	private readonly string _outputDir; //Field offset: 0x18
	private readonly string _inputDir; //Field offset: 0x20

	public JsonSplitter(string inputDir, string outputDir, String[] idFields = null) { }

	[IteratorStateMachine(typeof(<CollectRefs>d__12))]
	private IEnumerable<String> CollectRefs(JToken token) { }

	private void FindObjectsWithId(JToken token, Dictionary<String, JObject> result) { }

	private string FormatRef(string path) { }

	public HashSet<String> GetAllRefs(string path, Dictionary<String, JObject> objectByPath) { }

	private Dictionary<String, JObject> GetJsonMap(JObject root) { }

	private Dictionary<String, Int32> GetReferenceCount(IEnumerable<JObject> objects) { }

	private static void PreserveExternalRefs(JToken oldToken, JToken newToken) { }

	public void SplitJson(string json) { }

	private void SwitchRef(JObject jObject, Dictionary<String, String> pathById, Dictionary<String, JObject> objectsById) { }

	private bool TryGetId(JObject jObject, out string id) { }

}

