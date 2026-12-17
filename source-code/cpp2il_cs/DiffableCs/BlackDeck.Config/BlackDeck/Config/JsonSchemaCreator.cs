namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
public class JsonSchemaCreator
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<Assembly, IEnumerable`1<Type>> <>9__8_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<JProperty, String> <>9__13_0; //Field offset: 0x10
		[Nullable(0)]
		public static Func<JProperty, String> <>9__13_1; //Field offset: 0x18
		[Nullable(0)]
		public static Func<JTokenType, String> <>9__14_0; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal IEnumerable<Type> <.ctor>b__8_0(Assembly t) { }

		[NullableContext(0)]
		internal string <GenerateSchema>b__13_0(JProperty p) { }

		[NullableContext(0)]
		internal string <GenerateSchema>b__13_1(JProperty p) { }

		[NullableContext(0)]
		internal string <MapJsonTypes>b__14_0(JTokenType t) { }

	}

	[CompilerGenerated]
	private sealed class <GetAllJsonFiles>d__20 : IEnumerable<String>, IEnumerable, IEnumerator<String>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private string <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		[Nullable(0)]
		public JsonSchemaCreator <>4__this; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private String[] <>7__wrap1; //Field offset: 0x30
		private int <>7__wrap2; //Field offset: 0x38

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
		public <GetAllJsonFiles>d__20(int <>1__state) { }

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

	[CompilerGenerated]
	private sealed class <GetAllTypes>d__26 : IEnumerable<String>, IEnumerable, IEnumerator<String>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private string <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private IEnumerable<String> filePaths; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public IEnumerable<String> <>3__filePaths; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private IEnumerator<String> <>7__wrap1; //Field offset: 0x38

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
		public <GetAllTypes>d__26(int <>1__state) { }

		private void <>m__Finally1() { }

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

	private readonly NamingStrategy _namingStrategy; //Field offset: 0x10
	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 1, 0, 1, 1})]
	private readonly Dictionary<Type, KeyValuePair`2<String, FieldInfo>[]> _fields; //Field offset: 0x18
	private readonly HashSet<Type> _allTypes; //Field offset: 0x20
	private readonly HashSet<Type> _generatedTypes; //Field offset: 0x28
	private readonly Dictionary<String, Type> _availableTypes; //Field offset: 0x30
	private readonly Dictionary<String, String> _typesMap; //Field offset: 0x38
	private readonly HashSet<String> _allJsonFileTypes; //Field offset: 0x40
	private string _env; //Field offset: 0x48

	public JsonSchemaCreator(NamingStrategy namingStrategy) { }

	[CompilerGenerated]
	[NullableContext(0)]
	private bool <GenerateSchema>b__10_0(Type x) { }

	private void CreteSchemaFile(string jsonName, ICollection<JObject> objects) { }

	private void GenerateSchema(Dictionary<String, Dictionary`2<UInt32, JObject>> jsonData, String[] files) { }

	private JObject GenerateSchema(string typeName, ICollection<JObject> objects) { }

	private String[] GetAllExternalJsonFiles() { }

	private String[] GetAllInternalJsonFiles() { }

	[IteratorStateMachine(typeof(<GetAllJsonFiles>d__20))]
	private IEnumerable<String> GetAllJsonFiles() { }

	[IteratorStateMachine(typeof(<GetAllTypes>d__26))]
	private IEnumerable<String> GetAllTypes(IEnumerable<String> filePaths) { }

	private KeyValuePair<String, FieldInfo> GetFieldInfoWithKey(FieldInfo fieldInfo) { }

	private JObject GetPropertiesForType(Type type, Dictionary<String, HashSet`1<JTokenType>> jsonProps = null) { }

	private JObject GetPropSchema(Type fieldType) { }

	private string GetRefPath(string typeName) { }

	private JObject GetSchemaForType(Type type, Dictionary<String, HashSet`1<JTokenType>> props = null) { }

	private JObject GetSchemaForUnknownType(string typeName, Dictionary<String, HashSet`1<JTokenType>> props = null) { }

	private KeyValuePair<String, FieldInfo>[] GetSerializeFields(Type type) { }

	private JToken MapJsonTypes(HashSet<JTokenType> types) { }

	private static string MapType(Type type) { }

	public void Run() { }

	private void SetSchemaForJson() { }

}

