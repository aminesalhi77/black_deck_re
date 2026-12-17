namespace System.Text.Json;

internal static class ThrowHelper
{

	public static void AddJsonExceptionInformation(ref WriteStack state, JsonException ex) { }

	private static ArgumentException GetArgumentException(string message) { }

	public static ArgumentException GetArgumentException_ReadInvalidUTF16(EncoderFallbackException innerException) { }

	private static ArgumentOutOfRangeException GetArgumentOutOfRangeException(string parameterName, string message) { }

	public static ArgumentOutOfRangeException GetArgumentOutOfRangeException_CommentEnumMustBeInRange(string parameterName) { }

	public static ArgumentOutOfRangeException GetArgumentOutOfRangeException_MaxDepthMustBePositive(string parameterName) { }

	public static FormatException GetFormatException() { }

	public static InvalidOperationException GetInvalidOperationException(ExceptionResource resource, int currentDepth, byte token, JsonTokenType tokenType) { }

	public static InvalidOperationException GetInvalidOperationException(string message, Exception innerException) { }

	private static InvalidOperationException GetInvalidOperationException(string message) { }

	public static InvalidOperationException GetInvalidOperationException_ReadInvalidUTF8(DecoderFallbackException innerException) { }

	internal static InvalidOperationException GetJsonElementWrongTypeException(string expectedTypeName, JsonTokenType actualType) { }

	internal static InvalidOperationException GetJsonElementWrongTypeException(string expectedTypeName, JsonValueKind actualType) { }

	internal static InvalidOperationException GetJsonElementWrongTypeException(JsonTokenType expectedType, JsonTokenType actualType) { }

	internal static InvalidOperationException GetJsonElementWrongTypeException(JsonValueKind expectedType, JsonValueKind actualType) { }

	public static JsonException GetJsonReaderException(ref Utf8JsonReader json, ExceptionResource resource, byte nextByte, ReadOnlySpan<Byte> bytes) { }

	internal static string GetPrintableString(byte value) { }

	private static string GetResourceString(ref Utf8JsonReader json, ExceptionResource resource, byte nextByte, string characters) { }

	private static string GetResourceString(ExceptionResource resource, int currentDepth, byte token, JsonTokenType tokenType) { }

	private static bool IsPrintable(byte value) { }

	public static NotSupportedException NotSupportedException_NodeCollectionIsReadOnly() { }

	[DoesNotReturn]
	public static void ReThrowWithPath(ref WriteStack state, Exception ex) { }

	[DoesNotReturn]
	public static void ThrowArgumentException(string message) { }

	[DoesNotReturn]
	public static void ThrowArgumentException(ReadOnlySpan<Char> propertyName, ReadOnlySpan<Char> value) { }

	[DoesNotReturn]
	public static void ThrowArgumentException_DuplicateKey(string propertyName) { }

	[DoesNotReturn]
	public static void ThrowArgumentException_InvalidUTF16(int charAsInt) { }

	[DoesNotReturn]
	public static void ThrowArgumentException_InvalidUTF8(ReadOnlySpan<Byte> value) { }

	[DoesNotReturn]
	public static void ThrowArgumentException_NodeArrayTooSmall(string paramName) { }

	[DoesNotReturn]
	public static void ThrowArgumentException_NodeValueNotAllowed(string paramName) { }

	[DoesNotReturn]
	public static void ThrowArgumentException_PropertyNameTooLarge(int tokenLength) { }

	[DoesNotReturn]
	public static void ThrowArgumentException_ValueNotSupported() { }

	[DoesNotReturn]
	public static void ThrowArgumentException_ValueTooLarge(int tokenLength) { }

	[DoesNotReturn]
	public static void ThrowArgumentOutOfRangeException_NodeArrayIndexNegative(string paramName) { }

	[DoesNotReturn]
	public static void ThrowInvalidOperationException(int currentDepth) { }

	[DoesNotReturn]
	public static void ThrowInvalidOperationException(string message) { }

	[DoesNotReturn]
	public static void ThrowInvalidOperationException(ExceptionResource resource, int currentDepth, byte token, JsonTokenType tokenType) { }

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_CannotSerializeInvalidType(Type type, Type parentClassType, MemberInfo memberInfo) { }

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_ConverterCanConvertMultipleTypes(Type runtimePropertyType, JsonConverter jsonConverter) { }

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_ExtensionDataCannotBindToCtorParam(JsonPropertyInfo jsonPropertyInfo) { }

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_IgnoreConditionOnValueTypeInvalid(string clrPropertyName, Type propertyDeclaringType) { }

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_JsonIncludeOnNonPublicInvalid(string memberName, Type declaringType) { }

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_JsonSerializerOptionsAlreadyBoundToContext() { }

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_MultiplePropertiesBindToConstructorParameters(Type parentType, string parameterName, string firstMatchName, string secondMatchName) { }

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_NamingPolicyReturnNull(JsonNamingPolicy namingPolicy) { }

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_NeedLargerSpan() { }

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_NodeAlreadyHasParent() { }

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_NodeCycleDetected() { }

	public static void ThrowInvalidOperationException_NoMetadataForTypeProperties(JsonSerializerContext context, Type type) { }

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_NumberHandlingOnPropertyInvalid(JsonPropertyInfo jsonPropertyInfo) { }

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_ReadInvalidUTF16() { }

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_ReadInvalidUTF16(int charAsInt) { }

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_SerializationConverterNotCompatible(Type converterType, Type type) { }

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_SerializationConverterOnAttributeInvalid(Type classType, MemberInfo memberInfo) { }

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_SerializationConverterOnAttributeNotCompatible(Type classTypeAttributeIsOn, MemberInfo memberInfo, Type typeToConvert) { }

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_SerializationDataExtensionPropertyInvalid(Type type, JsonPropertyInfo jsonPropertyInfo) { }

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_SerializationDuplicateAttribute(Type attribute, Type classType, MemberInfo memberInfo) { }

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_SerializationDuplicateTypeAttribute(Type classType, Type attribute) { }

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_SerializationDuplicateTypeAttribute(Type classType) { }

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_SerializerConverterFactoryReturnsJsonConverterFactorty(Type converterType) { }

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_SerializerConverterFactoryReturnsNull(Type converterType) { }

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_SerializerOptionsImmutable(JsonSerializerContext context) { }

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_SerializerPropertyNameConflict(Type type, JsonPropertyInfo jsonPropertyInfo) { }

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_SerializerPropertyNameNull(Type parentType, JsonPropertyInfo jsonPropertyInfo) { }

	[DoesNotReturn]
	public static void ThrowInvalidOperationOrArgumentException(ReadOnlySpan<Char> propertyName, int currentDepth) { }

	[DoesNotReturn]
	public static void ThrowJsonException(string message = null) { }

	[DoesNotReturn]
	public static void ThrowJsonException_DeserializeUnableToConvertValue(Type propertyType) { }

	[DoesNotReturn]
	public static void ThrowJsonException_SerializationConverterWrite(JsonConverter converter) { }

	[DoesNotReturn]
	public static void ThrowJsonException_SerializerCycleDetected(int maxDepth) { }

	[DoesNotReturn]
	public static void ThrowJsonReaderException(ref Utf8JsonReader json, ExceptionResource resource, byte nextByte = 0, ReadOnlySpan<Byte> bytes = null) { }

	[DoesNotReturn]
	public static void ThrowMissingMemberException_MissingFSharpCoreMember(string missingFsharpCoreMember) { }

	[DoesNotReturn]
	public static void ThrowNotSupportedException(ref WriteStack state, NotSupportedException ex) { }

	[DoesNotReturn]
	public static void ThrowNotSupportedException_BuiltInConvertersNotRooted(Type type) { }

	[DoesNotReturn]
	public static void ThrowNotSupportedException_DictionaryKeyTypeNotSupported(Type keyType, JsonConverter converter) { }

	[DoesNotReturn]
	public static void ThrowNotSupportedException_NodeCollectionIsReadOnly() { }

	[DoesNotReturn]
	public static void ThrowNotSupportedException_NoMetadataForType(Type type) { }

	[DoesNotReturn]
	public static void ThrowNotSupportedException_SerializationNotSupported(Type propertyType) { }

	[DoesNotReturn]
	public static void ThrowNotSupportedException_TypeRequiresAsyncSerialization(Type propertyType) { }

	[DoesNotReturn]
	public static void ThrowOutOfMemoryException(uint capacity) { }

	[DoesNotReturn]
	public static void ThrowOutOfMemoryException_BufferMaximumSizeExceeded(uint capacity) { }

}

