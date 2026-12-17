namespace System.Text.Json;

[IsReadOnly]
internal struct JsonEncodedText : IEquatable<JsonEncodedText>
{
	internal readonly Byte[] _utf8Value; //Field offset: 0x0
	internal readonly string _value; //Field offset: 0x8

	public ReadOnlySpan<Byte> EncodedUtf8Bytes
	{
		 get { } //Length: 112
	}

	private JsonEncodedText(Byte[] utf8Value) { }

	[NullableContext(1)]
	public static JsonEncodedText Encode(string value, JavaScriptEncoder encoder = null) { }

	public static JsonEncodedText Encode(ReadOnlySpan<Char> value, JavaScriptEncoder encoder = null) { }

	private static JsonEncodedText EncodeHelper(ReadOnlySpan<Byte> utf8Value, JavaScriptEncoder encoder) { }

	public override bool Equals(JsonEncodedText other) { }

	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	public ReadOnlySpan<Byte> get_EncodedUtf8Bytes() { }

	public virtual int GetHashCode() { }

	[NullableContext(1)]
	public virtual string ToString() { }

	private static JsonEncodedText TranscodeAndEncode(ReadOnlySpan<Char> value, JavaScriptEncoder encoder) { }

}

