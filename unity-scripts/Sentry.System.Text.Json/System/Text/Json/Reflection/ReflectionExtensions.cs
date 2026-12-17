using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace System.Text.Json.Reflection;

internal static class ReflectionExtensions
{
	private static readonly Type s_nullableType;

	public static Type GetCompatibleGenericBaseClass(this Type type, Type baseType, Type objectType = null, bool sourceGenType = false)
	{
		return null;
	}

	[UnconditionalSuppressMessage("ReflectionAnalysis", "IL2070:UnrecognizedReflectionPattern", Justification = "The 'interfaceType' must exist and so trimmer kept it. In which case It also kept it on any type which implements it. The below call to GetInterfaces may return fewer results when trimmed but it will return the 'interfaceType' if the type implemented it, even after trimming.")]
	public static Type GetCompatibleGenericInterface(this Type type, Type interfaceType)
	{
		return null;
	}

	public static bool IsImmutableDictionaryType(this Type type, bool sourceGenType = false)
	{
		return false;
	}

	public static bool IsImmutableEnumerableType(this Type type, bool sourceGenType = false)
	{
		return false;
	}

	public static string GetImmutableDictionaryConstructingTypeName(this Type type, bool sourceGenType = false)
	{
		return null;
	}

	public static string GetImmutableEnumerableConstructingTypeName(this Type type, bool sourceGenType = false)
	{
		return null;
	}

	private static bool OpenGenericTypesHaveSamePrefix(Type t1, Type t2)
	{
		return false;
	}

	private static string GetBaseNameFromGenericType(Type genericType, bool sourceGenType)
	{
		return null;
	}

	private static string GetBaseNameFromGenericTypeDef(Type genericTypeDef)
	{
		return null;
	}

	public static bool IsVirtual(this PropertyInfo propertyInfo)
	{
		return false;
	}

	public static bool IsKeyValuePair(this Type type, Type keyValuePairType = null)
	{
		return false;
	}

	public static bool TryGetDeserializationConstructor([DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.NonPublicConstructors)] this Type type, bool useDefaultCtorInAnnotatedStructs, out ConstructorInfo deserializationCtor)
	{
		deserializationCtor = null;
		return false;
	}

	public static object GetDefaultValue(this ParameterInfo parameterInfo)
	{
		return null;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool IsNullableOfT(this Type type)
	{
		return false;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool CanBeNull(this Type type)
	{
		return false;
	}

	public static bool IsAssignableFromInternal(this Type type, Type from)
	{
		return false;
	}

	private static bool HasJsonConstructorAttribute(ConstructorInfo constructorInfo)
	{
		return false;
	}
}
