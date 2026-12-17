using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;

namespace System.Text.Json.Serialization.Metadata;

internal sealed class ReflectionMemberAccessor : MemberAccessor
{
	private class ConstructorContext
	{
		[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)]
		private readonly Type _type;

		public ConstructorContext([DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] Type type)
		{
		}

		public object CreateInstance()
		{
			return null;
		}
	}

	public override JsonTypeInfo.ConstructorDelegate CreateConstructor([DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] Type type)
	{
		return null;
	}

	public override Func<object[], T> CreateParameterizedConstructor<T>(ConstructorInfo constructor)
	{
		return null;
	}

	public override Action<TCollection, object> CreateAddMethodDelegate<TCollection>()
	{
		return null;
	}

	[RequiresUnreferencedCode("System.Collections.Immutable converters use Reflection to find and create Immutable Collection types, which requires unreferenced code.")]
	public override Func<IEnumerable<TElement>, TCollection> CreateImmutableEnumerableCreateRangeDelegate<TCollection, TElement>()
	{
		return null;
	}

	[RequiresUnreferencedCode("System.Collections.Immutable converters use Reflection to find and create Immutable Collection types, which requires unreferenced code.")]
	public override Func<IEnumerable<KeyValuePair<TKey, TValue>>, TCollection> CreateImmutableDictionaryCreateRangeDelegate<TCollection, TKey, TValue>()
	{
		return null;
	}

	public override Func<object, TProperty> CreatePropertyGetter<TProperty>(PropertyInfo propertyInfo)
	{
		return null;
	}

	public override Action<object, TProperty> CreatePropertySetter<TProperty>(PropertyInfo propertyInfo)
	{
		return null;
	}

	public override Func<object, TProperty> CreateFieldGetter<TProperty>(FieldInfo fieldInfo)
	{
		return null;
	}

	public override Action<object, TProperty> CreateFieldSetter<TProperty>(FieldInfo fieldInfo)
	{
		return null;
	}
}
