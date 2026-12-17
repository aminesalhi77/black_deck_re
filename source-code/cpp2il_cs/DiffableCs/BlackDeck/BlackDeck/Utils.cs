namespace BlackDeck;

[Extension]
[Nullable(0)]
[NullableContext(1)]
public static class Utils
{
	[CompilerGenerated]
	private sealed class <>c__39
	{
		[Nullable(0)]
		public static readonly <>c__39<T> <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<FieldInfo, Boolean> <>9__39_0; //Field offset: 0x0
		[Nullable(0)]
		public static Func<FieldInfo, T> <>9__39_1; //Field offset: 0x0

		private static <>c__39`1() { }

		public <>c__39`1() { }

		[NullableContext(0)]
		internal bool <GetAllPublicConstantValues>b__39_0(FieldInfo fi) { }

		[NullableContext(0)]
		internal T <GetAllPublicConstantValues>b__39_1(FieldInfo x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass20_0
	{
		[Nullable(0)]
		public string name; //Field offset: 0x10
		[Nullable(0)]
		public Type jsonConverterType; //Field offset: 0x18
		[Nullable(0)]
		public Func<Assembly, Boolean> <>9__0; //Field offset: 0x20
		[Nullable(0)]
		public Func<Type, Boolean> <>9__1; //Field offset: 0x28

		public <>c__DisplayClass20_0() { }

		[NullableContext(0)]
		internal bool <SearchConverters>b__0(Assembly asm) { }

		[NullableContext(0)]
		internal bool <SearchConverters>b__1(Type type) { }

	}

	[CompilerGenerated]
	private sealed class <Yield>d__41 : IEnumerable<T>, IEnumerable, IEnumerator<T>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		private T <>2__current; //Field offset: 0x0
		private int <>l__initialThreadId; //Field offset: 0x0
		[Nullable(0)]
		private T item; //Field offset: 0x0
		[Nullable(0)]
		public T <>3__item; //Field offset: 0x0

		private override T System.Collections.Generic.IEnumerator<T>.Current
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
		public <Yield>d__41`1(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

		[DebuggerHidden]
		private override T System.Collections.Generic.IEnumerator<T>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	private static readonly JsonSerializer Serializer; //Field offset: 0x0
	public static readonly JsonSerializerSettings Settings; //Field offset: 0x8
	public static readonly JsonSerializerSettings SettingsNoConveters; //Field offset: 0x10
	private static readonly JsonSerializerSettings SettingsFormatting; //Field offset: 0x18
	private static readonly JsonSerializerSettings SettingsWithDefaults; //Field offset: 0x20
	private static readonly JsonSerializerSettings SettingsFormattingWithDefaults; //Field offset: 0x28

	public static string AppPlatform
	{
		 get { } //Length: 292
	}

	public static long Timestamp
	{
		 get { } //Length: 260
	}

	public static long TimestampMilliseconds
	{
		 get { } //Length: 260
	}

	private static Utils() { }

	public static DateTime CalculateDateTime(long milliseconds) { }

	public static long CalculateTimestamp(DateTime time) { }

	public static MemoryStream CompressStream(Byte[] data) { }

	public static DayOfWeek ConvertDayOfWeek(DayOfWeek dayOfWeek) { }

	public static MemoryStream DecompressStream(Byte[] data) { }

	public static object Deserialize(string json, Type type, bool format = false, bool defaults = false) { }

	public static object Deserialize(string json, bool format = false, bool defaults = false) { }

	public static T Deserialize(string json, bool format = false, bool defaults = false) { }

	[NullableContext(2)]
	public static T DeserializeNoConverters(string json) { }

	public static T DeserializeRaw(string json, IReadOnlyList<JsonConverter> converters) { }

	public static Type FindType(Type baseType) { }

	public static List<Type> FindTypes(Type baseType) { }

	public static string GeneratePlayerName(string playerId) { }

	public static string get_AppPlatform() { }

	public static long get_Timestamp() { }

	public static long get_TimestampMilliseconds() { }

	[Extension]
	public static List<T> GetAllPublicConstantValues(Type type) { }

	public static IReadOnlyList<T> GetEnumValues(T[] excludeValues) { }

	public static string GetNameFromUniq(string uniqName) { }

	public static int GuidToNumber(Guid guid, int minValue, int maxValue) { }

	[Extension]
	public static bool IsValidTime(DateTime time) { }

	public static void Populate(string json, T data) { }

	[Extension]
	private static T[] RemoteAt(T[] data, int index) { }

	private static List<JsonConverter> SearchConverters(string name) { }

	public static string Serialize(in T obj, bool format = false, bool defaults = false) { }

	public static string ToCamelCase(string source, bool firstUpper) { }

	public static JToken ToJToken(string data) { }

	public static JToken ToJToken(in object obj) { }

	public static T ToObject(JToken token) { }

	public static string Unzip(string dataCompressed) { }

	[IteratorStateMachine(typeof(<Yield>d__41`1))]
	public static IEnumerable<T> Yield(T item) { }

	public static string Zip(string dataString) { }

}

