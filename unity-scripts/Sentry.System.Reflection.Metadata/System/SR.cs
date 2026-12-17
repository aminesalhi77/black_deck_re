using System.Resources;

namespace System;

internal static class SR
{
	private static readonly bool s_usingResourceKeys;

	private static ResourceManager s_resourceManager;

	internal static ResourceManager ResourceManager => null;

	internal static string ImageTooSmall => null;

	internal static string InvalidCorHeaderSize => null;

	internal static string InvalidHandle => null;

	internal static string InvalidMetadataSectionSpan => null;

	internal static string InvalidPESignature => null;

	internal static string InvalidToken => null;

	internal static string PEImageNotAvailable => null;

	internal static string MissingDataDirectory => null;

	internal static string SectionTooSmall => null;

	internal static string StreamMustSupportReadAndSeek => null;

	internal static string UnknownFileFormat => null;

	internal static string UnknownPEMagicValue => null;

	internal static string MetadataTableNotSorted => null;

	internal static string ModuleTableInvalidNumberOfRows => null;

	internal static string UnknownTables => null;

	internal static string IllegalTablesInCompressedMetadataStream => null;

	internal static string TableRowCountSpaceTooSmall => null;

	internal static string OutOfBoundsRead => null;

	internal static string MetadataHeaderTooSmall => null;

	internal static string MetadataSignature => null;

	internal static string NotEnoughSpaceForVersionString => null;

	internal static string StreamHeaderTooSmall => null;

	internal static string NotEnoughSpaceForStreamHeaderName => null;

	internal static string NotEnoughSpaceForStringStream => null;

	internal static string NotEnoughSpaceForBlobStream => null;

	internal static string NotEnoughSpaceForGUIDStream => null;

	internal static string NotEnoughSpaceForMetadataStream => null;

	internal static string InvalidMetadataStreamFormat => null;

	internal static string MetadataTablesTooSmall => null;

	internal static string MetadataTableHeaderTooSmall => null;

	internal static string WinMDMissingMscorlibRef => null;

	internal static string UnexpectedStreamEnd => null;

	internal static string InvalidNumberOfSections => null;

	internal static string InvalidCompressedInteger => null;

	internal static string InvalidDocumentName => null;

	internal static string RowIdOrHeapOffsetTooLarge => null;

	internal static string StreamTooLarge => null;

	internal static string ImageTooSmallOrContainsInvalidOffsetOrCount => null;

	internal static string MetadataStringDecoderEncodingMustBeUtf8 => null;

	internal static string InvalidRowCount => null;

	internal static string InvalidEntryPointToken => null;

	internal static string SequencePointValueOutOfRange => null;

	internal static string InvalidDirectoryRVA => null;

	internal static string InvalidDirectorySize => null;

	internal static string InvalidDebugDirectoryEntryCharacteristics => null;

	internal static string UnexpectedCodeViewDataSignature => null;

	internal static string InvalidPdbChecksumDataFormat => null;

	internal static string UnexpectedDebugDirectoryType => null;

	private static bool UsingResourceKeys()
	{
		return false;
	}

	internal static string GetResourceString(string resourceKey, string? defaultString = null)
	{
		return null;
	}

	internal static string Format(string resourceFormat, object? p1)
	{
		return null;
	}
}
