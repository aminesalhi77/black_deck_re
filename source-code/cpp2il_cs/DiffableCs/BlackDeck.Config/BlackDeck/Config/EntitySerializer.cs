namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
public class EntitySerializer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 2})]
		public static Func<Type, Object> <>9__33_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal object <ParseCollection>b__33_0(Type x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass16_0
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		public KeyValuePair<String, Entity> collectionsKvp; //Field offset: 0x10
		[Nullable(0)]
		public EntitySerializer <>4__this; //Field offset: 0x20

		public <>c__DisplayClass16_0() { }

		[NullableContext(0)]
		internal EntityData[] <Init>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass16_1
	{
		[Nullable(0)]
		public EntityData[] result; //Field offset: 0x10
		[Nullable(0)]
		public EntitySerializer <>4__this; //Field offset: 0x18

		public <>c__DisplayClass16_1() { }

		internal void <Init>b__1() { }

	}

	[CompilerGenerated]
	private struct <Init>d__16 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public EntitySerializer <>4__this; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		public IDictionary<String, Entity> collections; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private List<EntityData[]> <results>5__2; //Field offset: 0x30
		[Nullable(0)]
		private IAsyncEnumerator<WhenEachResult`1<EntityData[]>> <>7__wrap2; //Field offset: 0x38
		[Nullable(0)]
		private object <>7__wrap3; //Field offset: 0x40
		private int <>7__wrap4; //Field offset: 0x48
		[Nullable(0)]
		private ValueTaskAwaiter<Boolean> <>u__1; //Field offset: 0x50
		private ValueTaskAwaiter <>u__2; //Field offset: 0x60
		private TaskAwaiter <>u__3; //Field offset: 0x70

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[Nullable(0)]
	private struct EntityData
	{
		public uint key; //Field offset: 0x0
		public Entity entity; //Field offset: 0x8
		[Nullable(2)]
		public object instance; //Field offset: 0x10
		public string typeName; //Field offset: 0x18

	}

	private readonly List<BaseConfig> _scriptableObjects; //Field offset: 0x10
	private readonly NamingStrategy _namingStrategy; //Field offset: 0x18
	private readonly Dictionary<Type, Int64> _timeLog; //Field offset: 0x20
	private readonly uint typeFullNameKey; //Field offset: 0x28
	private readonly uint nameKey; //Field offset: 0x2C
	private readonly uint nameRef; //Field offset: 0x30
	private readonly uint nameValue; //Field offset: 0x34
	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 1, 0, 1})]
	private readonly ConcurrentDictionary<Type, KeyValuePair`2<UInt32, FieldInfo>[]> _fields; //Field offset: 0x38
	[Nullable(new IL2CPP_TYPE_U1[] {1, 0, 1, 1})]
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"entity", "type"})]
	private Dictionary<Int64, ValueTuple`2<Entity, String>> _collections; //Field offset: 0x40
	private readonly Dictionary<Int64, Object> _instanceMap; //Field offset: 0x48

	public IReadOnlyList<BaseConfig> ScriptableObjects
	{
		 get { } //Length: 8
	}

	public IReadOnlyDictionary<Type, Int64> TimeLog
	{
		 get { } //Length: 8
	}

	public EntitySerializer(NamingStrategy namingStrategy) { }

	public EntitySerializer(NamingStrategy namingStrategy, IDictionary<String, Entity> collections) { }

	private object ApplyRef(long reference, Type type) { }

	private void CallAfterDeserialize(object instance) { }

	private object ChangeType(DateTime dateTime, Type type) { }

	private object ChangeType(object obj, Type type) { }

	private object ChangeType(List list, Type type) { }

	private object CreateInstance(Type type, Entity entity, string typeName) { }

	private object CreateObject(Entity entity, Type type, string typeName = null) { }

	public IReadOnlyList<BaseConfig> get_ScriptableObjects() { }

	public IReadOnlyDictionary<Type, Int64> get_TimeLog() { }

	private KeyValuePair<UInt32, FieldInfo> GetFieldInfoWithKey(FieldInfo fieldInfo) { }

	private KeyValuePair<UInt32, FieldInfo>[] GetSerializeFilds(Type type) { }

	private Type GetType(string typeName) { }

	[AsyncStateMachine(typeof(<Init>d__16))]
	public Task Init(IDictionary<String, Entity> collections) { }

	private void InitInstance(EntityData[] entityData) { }

	private void InitObject(Entity entity, object result) { }

	private bool IsCollection(Type type) { }

	private EntityData[] ParseCollection(string typeName, Entity entity) { }

	private object ParsEnum(Type enumType, string value) { }

	public T ToObject(Entity entity) { }

	private object ToObject(Entity entity, Type type, string typeName = null) { }

	private bool TryApplyRef(Entity entity, Type type, out object result) { }

}

