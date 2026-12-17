namespace System.Text.Json;

internal struct JsonReaderState
{
	internal long _lineNumber; //Field offset: 0x0
	internal long _bytePositionInLine; //Field offset: 0x8
	internal bool _inObject; //Field offset: 0x10
	internal bool _isNotPrimitive; //Field offset: 0x11
	internal bool _stringHasEscaping; //Field offset: 0x12
	internal bool _trailingCommaBeforeComment; //Field offset: 0x13
	internal JsonTokenType _tokenType; //Field offset: 0x14
	internal JsonTokenType _previousTokenType; //Field offset: 0x15
	internal JsonReaderOptions _readerOptions; //Field offset: 0x18
	internal BitStack _bitStack; //Field offset: 0x20

	public JsonReaderOptions Options
	{
		 get { } //Length: 8
	}

	public JsonReaderState(JsonReaderOptions options = null) { }

	public JsonReaderOptions get_Options() { }

}

