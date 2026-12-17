namespace System.Text.Json.Serialization.Metadata;

internal abstract class MemberAccessor
{

	protected MemberAccessor() { }

	public abstract Action<TCollection, Object> CreateAddMethodDelegate() { }

	public abstract ConstructorDelegate CreateConstructor(Type classType) { }

	public abstract Func<Object, TProperty> CreateFieldGetter(FieldInfo fieldInfo) { }

	public abstract Action<Object, TProperty> CreateFieldSetter(FieldInfo fieldInfo) { }

	[RequiresUnreferencedCode("System.Collections.Immutable converters use Reflection to find and create Immutable Collection types, which requires unreferenced code.")]
	public abstract Func<IEnumerable`1<KeyValuePair`2<TKey, TValue>>, TCollection> CreateImmutableDictionaryCreateRangeDelegate() { }

	[RequiresUnreferencedCode("System.Collections.Immutable converters use Reflection to find and create Immutable Collection types, which requires unreferenced code.")]
	public abstract Func<IEnumerable`1<TElement>, TCollection> CreateImmutableEnumerableCreateRangeDelegate() { }

	public abstract Func<Object[], T> CreateParameterizedConstructor(ConstructorInfo constructor) { }

	public abstract Func<Object, TProperty> CreatePropertyGetter(PropertyInfo propertyInfo) { }

	public abstract Action<Object, TProperty> CreatePropertySetter(PropertyInfo propertyInfo) { }

}

