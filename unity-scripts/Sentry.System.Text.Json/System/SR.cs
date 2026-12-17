using System.Resources;

namespace System;

internal static class SR
{
	private static readonly bool s_usingResourceKeys;

	private static ResourceManager s_resourceManager;

	internal static ResourceManager ResourceManager => null;

	internal static string ArrayDepthTooLarge => null;

	internal static string CannotReadIncompleteUTF16 => null;

	internal static string CannotReadInvalidUTF16 => null;

	internal static string CannotStartObjectArrayAfterPrimitiveOrClose => null;

	internal static string CannotStartObjectArrayWithoutProperty => null;

	internal static string CannotTranscodeInvalidUtf8 => null;

	internal static string CannotTranscodeInvalidUtf16 => null;

	internal static string CannotEncodeInvalidUTF16 => null;

	internal static string CannotEncodeInvalidUTF8 => null;

	internal static string CannotWritePropertyWithinArray => null;

	internal static string CannotWritePropertyAfterProperty => null;

	internal static string CannotWriteValueAfterPrimitiveOrClose => null;

	internal static string CannotWriteValueWithinObject => null;

	internal static string DepthTooLarge => null;

	internal static string EndOfCommentNotFound => null;

	internal static string EndOfStringNotFound => null;

	internal static string ExpectedEndAfterSingleJson => null;

	internal static string ExpectedEndOfDigitNotFound => null;

	internal static string ExpectedFalse => null;

	internal static string ExpectedJsonTokens => null;

	internal static string ExpectedOneCompleteToken => null;

	internal static string ExpectedNextDigitEValueNotFound => null;

	internal static string ExpectedNull => null;

	internal static string ExpectedSeparatorAfterPropertyNameNotFound => null;

	internal static string ExpectedStartOfPropertyNotFound => null;

	internal static string ExpectedStartOfPropertyOrValueNotFound => null;

	internal static string ExpectedStartOfValueNotFound => null;

	internal static string ExpectedTrue => null;

	internal static string ExpectedValueAfterPropertyNameNotFound => null;

	internal static string FailedToGetLargerSpan => null;

	internal static string FoundInvalidCharacter => null;

	internal static string InvalidCharacterAfterEscapeWithinString => null;

	internal static string InvalidCharacterWithinString => null;

	internal static string InvalidEndOfJsonNonPrimitive => null;

	internal static string InvalidHexCharacterWithinString => null;

	internal static string JsonElementHasWrongType => null;

	internal static string MaxDepthMustBePositive => null;

	internal static string CommentHandlingMustBeValid => null;

	internal static string MismatchedObjectArray => null;

	internal static string CannotWriteEndAfterProperty => null;

	internal static string ObjectDepthTooLarge => null;

	internal static string PropertyNameTooLarge => null;

	internal static string RequiredDigitNotFoundAfterDecimal => null;

	internal static string RequiredDigitNotFoundAfterSign => null;

	internal static string RequiredDigitNotFoundEndOfData => null;

	internal static string SpecialNumberValuesNotSupported => null;

	internal static string ValueTooLarge => null;

	internal static string ZeroDepthAtEnd => null;

	internal static string DeserializeUnableToConvertValue => null;

	internal static string BufferWriterAdvancedTooFar => null;

	internal static string ExpectedStartOfPropertyOrValueAfterComment => null;

	internal static string TrailingCommaNotAllowedBeforeArrayEnd => null;

	internal static string TrailingCommaNotAllowedBeforeObjectEnd => null;

	internal static string SerializerOptionsImmutable => null;

	internal static string StreamNotWritable => null;

	internal static string SerializerPropertyNameConflict => null;

	internal static string SerializerPropertyNameNull => null;

	internal static string SerializationDataExtensionPropertyInvalid => null;

	internal static string SerializationDuplicateTypeAttribute => null;

	internal static string SerializationNotSupportedType => null;

	internal static string TypeRequiresAsyncSerialization => null;

	internal static string InvalidCharacterAtStartOfComment => null;

	internal static string UnexpectedEndOfDataWhileReadingComment => null;

	internal static string NotEnoughData => null;

	internal static string UnexpectedEndOfLineSeparator => null;

	internal static string SerializationConverterOnAttributeNotCompatible => null;

	internal static string SerializationConverterOnAttributeInvalid => null;

	internal static string SerializationConverterNotCompatible => null;

	internal static string SerializationConverterWrite => null;

	internal static string NamingPolicyReturnNull => null;

	internal static string SerializationDuplicateAttribute => null;

	internal static string SerializeUnableToSerialize => null;

	internal static string SerializerCycleDetected => null;

	internal static string InvalidLeadingZeroInNumber => null;

	internal static string MultipleMembersBindWithConstructorParameter => null;

	internal static string SerializerConverterFactoryReturnsNull => null;

	internal static string SerializationNotSupportedParentType => null;

	internal static string ExtensionDataCannotBindToCtorParam => null;

	internal static string BufferMaximumSizeExceeded => null;

	internal static string CannotSerializeInvalidType => null;

	internal static string SerializeTypeInstanceNotSupported => null;

	internal static string JsonIncludeOnNonPublicInvalid => null;

	internal static string CannotSerializeInvalidMember => null;

	internal static string DefaultIgnoreConditionAlreadySpecified => null;

	internal static string DefaultIgnoreConditionInvalid => null;

	internal static string DictionaryKeyTypeNotSupported => null;

	internal static string IgnoreConditionOnValueTypeInvalid => null;

	internal static string NumberHandlingOnPropertyInvalid => null;

	internal static string ConverterCanConvertMultipleTypes => null;

	internal static string SerializerConverterFactoryReturnsJsonConverterFactory => null;

	internal static string NodeAlreadyHasParent => null;

	internal static string NodeCycleDetected => null;

	internal static string NodeValueNotAllowed => null;

	internal static string NodeWrongType => null;

	internal static string NodeDuplicateKey => null;

	internal static string SerializerContextOptionsImmutable => null;

	internal static string OptionsAlreadyBoundToContext => null;

	internal static string BuiltInConvertersNotRooted => null;

	internal static string NoMetadataForType => null;

	internal static string NodeCollectionIsReadOnly => null;

	internal static string NodeArrayIndexNegative => null;

	internal static string NodeArrayTooSmall => null;

	internal static string NoMetadataForTypeProperties => null;

	internal static string MissingFSharpCoreMember => null;

	internal static string FSharpDiscriminatedUnionsNotSupported => null;

	private static bool UsingResourceKeys()
	{
		return false;
	}

	internal static string GetResourceString(string resourceKey)
	{
		return null;
	}

	internal static string Format(string resourceFormat, object p1)
	{
		return null;
	}

	internal static string Format(string resourceFormat, object p1, object p2)
	{
		return null;
	}

	internal static string Format(string resourceFormat, object p1, object p2, object p3)
	{
		return null;
	}

	internal static string Format(string resourceFormat, params object[] args)
	{
		return null;
	}
}
