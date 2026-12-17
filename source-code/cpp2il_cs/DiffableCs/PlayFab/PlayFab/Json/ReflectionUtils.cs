namespace PlayFab.Json;

[GeneratedCode("reflection-utils", "1.0.0")]
[Nullable(0)]
[NullableContext(1)]
internal class ReflectionUtils
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass26_0
	{
		[Nullable(0)]
		public ConstructorInfo constructorInfo; //Field offset: 0x10

		public <>c__DisplayClass26_0() { }

		internal object <GetConstructorByReflection>b__0(Object[] args) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass30_0
	{
		[Nullable(0)]
		public MethodInfo methodInfo; //Field offset: 0x10

		public <>c__DisplayClass30_0() { }

		internal object <GetGetMethodByReflection>b__0(object source) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass31_0
	{
		[Nullable(0)]
		public FieldInfo fieldInfo; //Field offset: 0x10

		public <>c__DisplayClass31_0() { }

		internal object <GetGetMethodByReflection>b__0(object source) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass34_0
	{
		[Nullable(0)]
		public MethodInfo methodInfo; //Field offset: 0x10

		public <>c__DisplayClass34_0() { }

		internal void <GetSetMethodByReflection>b__0(object source, object value) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass35_0
	{
		[Nullable(0)]
		public FieldInfo fieldInfo; //Field offset: 0x10

		public <>c__DisplayClass35_0() { }

		internal void <GetSetMethodByReflection>b__0(object source, object value) { }

	}

	[NullableContext(0)]
	internal sealed class ConstructorDelegate : MulticastDelegate
	{

		public ConstructorDelegate(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(Object[] args, AsyncCallback callback, object object) { }

		public override object EndInvoke(IAsyncResult result) { }

		[NullableContext(1)]
		public override object Invoke(Object[] args) { }

	}

	[NullableContext(0)]
	internal sealed class GetDelegate : MulticastDelegate
	{

		public GetDelegate(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(object source, AsyncCallback callback, object object) { }

		public override object EndInvoke(IAsyncResult result) { }

		[NullableContext(1)]
		public override object Invoke(object source) { }

	}

	[NullableContext(0)]
	internal sealed class SetDelegate : MulticastDelegate
	{

		public SetDelegate(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(object source, object value, AsyncCallback callback, object object) { }

		public override void EndInvoke(IAsyncResult result) { }

		[NullableContext(1)]
		public override void Invoke(object source, object value) { }

	}

	[DefaultMember("Item")]
	[Nullable(0)]
	internal sealed class ThreadSafeDictionary : IDictionary<TKey, TValue>, ICollection<KeyValuePair`2<TKey, TValue>>, IEnumerable<KeyValuePair`2<TKey, TValue>>, IEnumerable
	{
		private readonly object _lock; //Field offset: 0x0
		private readonly ThreadSafeDictionaryValueFactory<TKey, TValue> _valueFactory; //Field offset: 0x0
		private Dictionary<TKey, TValue> _dictionary; //Field offset: 0x0

		public override int Count
		{
			 get { } //Length: 36
		}

		public override bool IsReadOnly
		{
			 get { } //Length: 52
		}

		public override TValue Item
		{
			 get { } //Length: 16
			 set { } //Length: 52
		}

		public override ICollection<TKey> Keys
		{
			 get { } //Length: 36
		}

		public override ICollection<TValue> Values
		{
			 get { } //Length: 36
		}

		public ThreadSafeDictionary`2(ThreadSafeDictionaryValueFactory<TKey, TValue> valueFactory) { }

		public override void Add(TKey key, TValue value) { }

		public override void Add(KeyValuePair<TKey, TValue> item) { }

		private TValue AddValue(TKey key) { }

		public override void Clear() { }

		public override bool Contains(KeyValuePair<TKey, TValue> item) { }

		public override bool ContainsKey(TKey key) { }

		public override void CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex) { }

		private TValue Get(TKey key) { }

		public override int get_Count() { }

		public override bool get_IsReadOnly() { }

		public override TValue get_Item(TKey key) { }

		public override ICollection<TKey> get_Keys() { }

		public override ICollection<TValue> get_Values() { }

		public override IEnumerator<KeyValuePair`2<TKey, TValue>> GetEnumerator() { }

		public override bool Remove(TKey key) { }

		public override bool Remove(KeyValuePair<TKey, TValue> item) { }

		public override void set_Item(TKey key, TValue value) { }

		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		public override bool TryGetValue(TKey key, out TValue value) { }

	}

	[NullableContext(0)]
	internal sealed class ThreadSafeDictionaryValueFactory : MulticastDelegate
	{

		public ThreadSafeDictionaryValueFactory`2(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(TKey key, AsyncCallback callback, object object) { }

		public override TValue EndInvoke(IAsyncResult result) { }

		[NullableContext(1)]
		public override TValue Invoke(TKey key) { }

	}

	[ThreadStatic]
	private static Object[] _1ObjArray; //Field offset: 0x80000000
	private static readonly Object[] EmptyObjects; //Field offset: 0x0

	private static ReflectionUtils() { }

	public ReflectionUtils() { }

	public static Attribute GetAttribute(MemberInfo info, Type type) { }

	public static Attribute GetAttribute(Type objectType, Type attributeType) { }

	public static ConstructorDelegate GetConstructorByReflection(Type type, Type[] argsType) { }

	public static ConstructorDelegate GetConstructorByReflection(ConstructorInfo constructorInfo) { }

	public static ConstructorInfo GetConstructorInfo(Type type, Type[] argsType) { }

	public static IEnumerable<ConstructorInfo> GetConstructors(Type type) { }

	public static ConstructorDelegate GetContructor(Type type, Type[] argsType) { }

	public static ConstructorDelegate GetContructor(ConstructorInfo constructorInfo) { }

	public static IEnumerable<FieldInfo> GetFields(Type type) { }

	public static Type GetGenericListElementType(Type type) { }

	public static Type[] GetGenericTypeArguments(Type type) { }

	public static GetDelegate GetGetMethod(PropertyInfo propertyInfo) { }

	public static GetDelegate GetGetMethod(FieldInfo fieldInfo) { }

	public static GetDelegate GetGetMethodByReflection(FieldInfo fieldInfo) { }

	public static GetDelegate GetGetMethodByReflection(PropertyInfo propertyInfo) { }

	public static MethodInfo GetGetterMethodInfo(PropertyInfo propertyInfo) { }

	public static IEnumerable<PropertyInfo> GetProperties(Type type) { }

	public static SetDelegate GetSetMethod(FieldInfo fieldInfo) { }

	public static SetDelegate GetSetMethod(PropertyInfo propertyInfo) { }

	public static SetDelegate GetSetMethodByReflection(FieldInfo fieldInfo) { }

	public static SetDelegate GetSetMethodByReflection(PropertyInfo propertyInfo) { }

	public static MethodInfo GetSetterMethodInfo(PropertyInfo propertyInfo) { }

	public static Type GetTypeInfo(Type type) { }

	public static bool IsAssignableFrom(Type type1, Type type2) { }

	public static bool IsNullableType(Type type) { }

	public static bool IsTypeDictionary(Type type) { }

	public static bool IsTypeGeneric(Type type) { }

	public static bool IsTypeGenericeCollectionInterface(Type type) { }

	public static bool IsValueType(Type type) { }

	public static object ToNullableType(object obj, Type nullableType) { }

}

