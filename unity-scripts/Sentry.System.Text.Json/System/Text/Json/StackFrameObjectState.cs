namespace System.Text.Json;

internal enum StackFrameObjectState : byte
{
	None = 0,
	StartToken = 1,
	ReadAheadNameOrEndObject = 2,
	ReadNameOrEndObject = 3,
	ReadAheadIdValue = 4,
	ReadAheadRefValue = 5,
	ReadIdValue = 6,
	ReadRefValue = 7,
	ReadAheadRefEndObject = 8,
	ReadRefEndObject = 9,
	ReadAheadValuesName = 10,
	ReadValuesName = 11,
	ReadAheadValuesStartArray = 12,
	ReadValuesStartArray = 13,
	PropertyValue = 14,
	CreatedObject = 15,
	ReadElements = 16,
	EndToken = 17,
	EndTokenValidation = 18
}
