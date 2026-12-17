namespace System.Text.Json.Serialization.Metadata;

internal sealed class ReflectionMemberAccessor : MemberAccessor
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass10_0
	{
		public FieldInfo fieldInfo; //Field offset: 0x0

		public <>c__DisplayClass10_0`1() { }

		internal void <CreateFieldSetter>b__0(object obj, TProperty value) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public int parameterCount; //Field offset: 0x0
		public ConstructorInfo constructor; //Field offset: 0x0

		public <>c__DisplayClass2_0`1() { }

		internal T <CreateParameterizedConstructor>b__0(Object[] arguments) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		public MethodInfo addMethod; //Field offset: 0x0

		public <>c__DisplayClass4_0`1() { }

		internal void <CreateAddMethodDelegate>b__0(TCollection collection, object element) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass7_0
	{
		public MethodInfo getMethodInfo; //Field offset: 0x0

		public <>c__DisplayClass7_0`1() { }

		internal TProperty <CreatePropertyGetter>b__0(object obj) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass8_0
	{
		public MethodInfo setMethodInfo; //Field offset: 0x0

		public <>c__DisplayClass8_0`1() { }

		internal void <CreatePropertySetter>b__0(object obj, TProperty value) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass9_0
	{
		public FieldInfo fieldInfo; //Field offset: 0x0

		public <>c__DisplayClass9_0`1() { }

		internal TProperty <CreateFieldGetter>b__0(object obj) { }

	}

	private class ConstructorContext
	{
		[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes::PublicConstructors (3))]
		private readonly Type _type; //Field offset: 0x10

		public ConstructorContext(Type type) { }

		public object CreateInstance() { }

	}


	public ReflectionMemberAccessor() { }

	public virtual Action<TCollection, Object> CreateAddMethodDelegate() { }

	public virtual ConstructorDelegate CreateConstructor(Type type) { }

	public virtual Func<Object, TProperty> CreateFieldGetter(FieldInfo fieldInfo) { }

	public virtual Action<Object, TProperty> CreateFieldSetter(FieldInfo fieldInfo) { }

	[RequiresUnreferencedCode("System.Collections.Immutable converters use Reflection to find and create Immutable Collection types, which requires unreferenced code.")]
	public virtual Func<IEnumerable`1<KeyValuePair`2<TKey, TValue>>, TCollection> CreateImmutableDictionaryCreateRangeDelegate() { }

	[RequiresUnreferencedCode("System.Collections.Immutable converters use Reflection to find and create Immutable Collection types, which requires unreferenced code.")]
	public virtual Func<IEnumerable`1<TElement>, TCollection> CreateImmutableEnumerableCreateRangeDelegate() { }

	public virtual Func<Object[], T> CreateParameterizedConstructor(ConstructorInfo constructor) { }

	public virtual Func<Object, TProperty> CreatePropertyGetter(PropertyInfo propertyInfo) { }

	public virtual Action<Object, TProperty> CreatePropertySetter(PropertyInfo propertyInfo) { }

}

