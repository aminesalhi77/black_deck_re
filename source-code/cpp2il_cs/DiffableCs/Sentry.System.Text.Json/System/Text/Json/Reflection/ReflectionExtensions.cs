namespace System.Text.Json.Reflection;

[Extension]
internal static class ReflectionExtensions
{
	private static readonly Type s_nullableType; //Field offset: 0x0

	private static ReflectionExtensions() { }

	[Extension]
	public static bool CanBeNull(Type type) { }

	private static string GetBaseNameFromGenericType(Type genericType, bool sourceGenType) { }

	private static string GetBaseNameFromGenericTypeDef(Type genericTypeDef) { }

	[Extension]
	public static Type GetCompatibleGenericBaseClass(Type type, Type baseType, Type objectType = null, bool sourceGenType = false) { }

	[Extension]
	[UnconditionalSuppressMessage("ReflectionAnalysis", "IL2070:UnrecognizedReflectionPattern", Justification = "The 'interfaceType' must exist and so trimmer kept it. In which case It also kept it on any type which implements it. The below call to GetInterfaces may return fewer results when trimmed but it will return the 'interfaceType' if the type implemented it, even after trimming.")]
	public static Type GetCompatibleGenericInterface(Type type, Type interfaceType) { }

	[Extension]
	public static object GetDefaultValue(ParameterInfo parameterInfo) { }

	[Extension]
	public static string GetImmutableDictionaryConstructingTypeName(Type type, bool sourceGenType = false) { }

	[Extension]
	public static string GetImmutableEnumerableConstructingTypeName(Type type, bool sourceGenType = false) { }

	private static bool HasJsonConstructorAttribute(ConstructorInfo constructorInfo) { }

	[Extension]
	public static bool IsAssignableFromInternal(Type type, Type from) { }

	[Extension]
	public static bool IsImmutableDictionaryType(Type type, bool sourceGenType = false) { }

	[Extension]
	public static bool IsImmutableEnumerableType(Type type, bool sourceGenType = false) { }

	[Extension]
	public static bool IsKeyValuePair(Type type, Type keyValuePairType = null) { }

	[Extension]
	public static bool IsNullableOfT(Type type) { }

	[Extension]
	public static bool IsVirtual(PropertyInfo propertyInfo) { }

	private static bool OpenGenericTypesHaveSamePrefix(Type t1, Type t2) { }

	[Extension]
	public static bool TryGetDeserializationConstructor(Type type, bool useDefaultCtorInAnnotatedStructs, out ConstructorInfo deserializationCtor) { }

}

