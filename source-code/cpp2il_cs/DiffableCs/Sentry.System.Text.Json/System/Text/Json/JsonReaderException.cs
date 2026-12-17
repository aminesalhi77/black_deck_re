namespace System.Text.Json;

internal sealed class JsonReaderException : JsonException
{

	public JsonReaderException(string message, long lineNumber, long bytePositionInLine) { }

	private JsonReaderException(SerializationInfo info, StreamingContext context) { }

}

