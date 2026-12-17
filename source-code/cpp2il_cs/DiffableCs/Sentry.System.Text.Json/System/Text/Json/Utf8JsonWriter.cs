namespace System.Text.Json;

[DebuggerDisplay("{DebuggerDisplay,nq}")]
internal sealed class Utf8JsonWriter : IDisposable, IAsyncDisposable
{
	[CompilerGenerated]
	private struct <DisposeAsync>d__37 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncValueTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public Utf8JsonWriter <>4__this; //Field offset: 0x28
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <FlushAsync>d__38 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public Utf8JsonWriter <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private static readonly int s_newLineLength; //Field offset: 0x0
	private static readonly Char[] s_singleLineCommentDelimiter; //Field offset: 0x8
	private IBufferWriter<Byte> _output; //Field offset: 0x10
	private Stream _stream; //Field offset: 0x18
	private ArrayBufferWriter<Byte> _arrayBufferWriter; //Field offset: 0x20
	private Memory<Byte> _memory; //Field offset: 0x28
	private bool _inObject; //Field offset: 0x38
	private JsonTokenType _tokenType; //Field offset: 0x39
	private BitStack _bitStack; //Field offset: 0x40
	private int _currentDepth; //Field offset: 0x58
	private JsonWriterOptions _options; //Field offset: 0x60
	[CompilerGenerated]
	private int <BytesPending>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private long <BytesCommitted>k__BackingField; //Field offset: 0x78

	public private long BytesCommitted
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private int BytesPending
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public int CurrentDepth
	{
		 get { } //Length: 12
	}

	private int Indentation
	{
		private get { } //Length: 12
	}

	internal JsonTokenType TokenType
	{
		internal get { } //Length: 8
	}

	private static Utf8JsonWriter() { }

	[NullableContext(1)]
	public Utf8JsonWriter(IBufferWriter<Byte> bufferWriter, JsonWriterOptions options = null) { }

	[NullableContext(1)]
	public Utf8JsonWriter(Stream utf8Json, JsonWriterOptions options = null) { }

	private void Base64EncodeAndWrite(ReadOnlySpan<Byte> bytes, Span<Byte> output, int encodingLength) { }

	private void CheckNotDisposed() { }

	public override void Dispose() { }

	[AsyncStateMachine(typeof(<DisposeAsync>d__37))]
	public override ValueTask DisposeAsync() { }

	private void FirstCallToGetMemory(int requiredSize) { }

	public void Flush() { }

	[AsyncStateMachine(typeof(<FlushAsync>d__38))]
	[NullableContext(1)]
	public Task FlushAsync(CancellationToken cancellationToken = null) { }

	[CompilerGenerated]
	public long get_BytesCommitted() { }

	[CompilerGenerated]
	public int get_BytesPending() { }

	public int get_CurrentDepth() { }

	private int get_Indentation() { }

	internal JsonTokenType get_TokenType() { }

	private void Grow(int requiredSize) { }

	private void ResetHelper() { }

	[CompilerGenerated]
	private void set_BytesCommitted(long value) { }

	[CompilerGenerated]
	private void set_BytesPending(int value) { }

	private void SetFlagToAddListSeparatorBeforeNextItem() { }

	private void TranscodeAndWrite(ReadOnlySpan<Char> escapedPropertyName, Span<Byte> output) { }

	private static bool TryFormatDouble(double value, Span<Byte> destination, out int bytesWritten) { }

	private static bool TryFormatSingle(float value, Span<Byte> destination, out int bytesWritten) { }

	private void UpdateBitStackOnStart(byte token) { }

	private void ValidateDepth() { }

	private void ValidateEnd(byte token) { }

	private void ValidatePropertyNameAndDepth(ReadOnlySpan<Char> propertyName) { }

	private void ValidateStart() { }

	private void ValidateWritingProperty(byte token) { }

	private void ValidateWritingProperty() { }

	private void ValidateWritingValue() { }

	private void WriteBase64ByOptions(ReadOnlySpan<Byte> bytes) { }

	private void WriteBase64Indented(ReadOnlySpan<Byte> bytes) { }

	private void WriteBase64Minimized(ReadOnlySpan<Byte> bytes) { }

	public void WriteBase64StringValue(ReadOnlySpan<Byte> bytes) { }

	[NullableContext(1)]
	public void WriteBoolean(string propertyName, bool value) { }

	public void WriteBoolean(ReadOnlySpan<Char> propertyName, bool value) { }

	public void WriteBooleanValue(bool value) { }

	private void WriteEnd(byte token) { }

	public void WriteEndArray() { }

	private void WriteEndIndented(byte token) { }

	private void WriteEndMinimized(byte token) { }

	public void WriteEndObject() { }

	private void WriteEndSlow(byte token) { }

	internal void WriteFloatingPointConstant(double value) { }

	internal void WriteFloatingPointConstant(float value) { }

	private void WriteLiteralByOptions(ReadOnlySpan<Byte> utf8Value) { }

	private void WriteLiteralByOptions(ReadOnlySpan<Byte> utf8PropertyName, ReadOnlySpan<Byte> value) { }

	private void WriteLiteralByOptions(ReadOnlySpan<Char> propertyName, ReadOnlySpan<Byte> value) { }

	private void WriteLiteralEscape(ReadOnlySpan<Char> propertyName, ReadOnlySpan<Byte> value) { }

	private void WriteLiteralEscapeProperty(ReadOnlySpan<Char> propertyName, ReadOnlySpan<Byte> value, int firstEscapeIndexProp) { }

	private void WriteLiteralHelper(ReadOnlySpan<Byte> utf8PropertyName, ReadOnlySpan<Byte> value) { }

	private void WriteLiteralIndented(ReadOnlySpan<Byte> utf8Value) { }

	private void WriteLiteralIndented(ReadOnlySpan<Byte> escapedPropertyName, ReadOnlySpan<Byte> value) { }

	private void WriteLiteralIndented(ReadOnlySpan<Char> escapedPropertyName, ReadOnlySpan<Byte> value) { }

	private void WriteLiteralMinimized(ReadOnlySpan<Char> escapedPropertyName, ReadOnlySpan<Byte> value) { }

	private void WriteLiteralMinimized(ReadOnlySpan<Byte> escapedPropertyName, ReadOnlySpan<Byte> value) { }

	private void WriteLiteralMinimized(ReadOnlySpan<Byte> utf8Value) { }

	private void WriteLiteralSection(ReadOnlySpan<Byte> escapedPropertyNameSection, ReadOnlySpan<Byte> value) { }

	private void WriteNewLine(Span<Byte> output) { }

	public void WriteNull(JsonEncodedText propertyName) { }

	[NullableContext(1)]
	public void WriteNull(string propertyName) { }

	public void WriteNull(ReadOnlySpan<Char> propertyName) { }

	internal void WriteNullSection(ReadOnlySpan<Byte> escapedPropertyNameSection) { }

	public void WriteNullValue() { }

	[NullableContext(1)]
	public void WriteNumber(string propertyName, int value) { }

	[NullableContext(1)]
	public void WriteNumber(string propertyName, long value) { }

	public void WriteNumber(ReadOnlySpan<Char> propertyName, long value) { }

	[CLSCompliant(False)]
	[NullableContext(1)]
	public void WriteNumber(string propertyName, ulong value) { }

	[CLSCompliant(False)]
	public void WriteNumber(ReadOnlySpan<Char> propertyName, ulong value) { }

	[NullableContext(1)]
	public void WriteNumber(string propertyName, double value) { }

	public void WriteNumber(ReadOnlySpan<Char> propertyName, double value) { }

	public void WriteNumber(ReadOnlySpan<Char> propertyName, float value) { }

	[NullableContext(1)]
	public void WriteNumber(string propertyName, float value) { }

	private void WriteNumberByOptions(ReadOnlySpan<Char> propertyName, float value) { }

	private void WriteNumberByOptions(ReadOnlySpan<Char> propertyName, long value) { }

	private void WriteNumberByOptions(ReadOnlySpan<Char> propertyName, ulong value) { }

	private void WriteNumberByOptions(ReadOnlySpan<Char> propertyName, double value) { }

	private void WriteNumberEscape(ReadOnlySpan<Char> propertyName, long value) { }

	private void WriteNumberEscape(ReadOnlySpan<Char> propertyName, ulong value) { }

	private void WriteNumberEscape(ReadOnlySpan<Char> propertyName, double value) { }

	private void WriteNumberEscape(ReadOnlySpan<Char> propertyName, float value) { }

	private void WriteNumberEscapeProperty(ReadOnlySpan<Char> propertyName, long value, int firstEscapeIndexProp) { }

	private void WriteNumberEscapeProperty(ReadOnlySpan<Char> propertyName, ulong value, int firstEscapeIndexProp) { }

	private void WriteNumberEscapeProperty(ReadOnlySpan<Char> propertyName, double value, int firstEscapeIndexProp) { }

	private void WriteNumberEscapeProperty(ReadOnlySpan<Char> propertyName, float value, int firstEscapeIndexProp) { }

	private void WriteNumberIndented(ReadOnlySpan<Char> escapedPropertyName, long value) { }

	private void WriteNumberIndented(ReadOnlySpan<Char> escapedPropertyName, ulong value) { }

	private void WriteNumberIndented(ReadOnlySpan<Char> escapedPropertyName, double value) { }

	private void WriteNumberIndented(ReadOnlySpan<Char> escapedPropertyName, float value) { }

	private void WriteNumberMinimized(ReadOnlySpan<Char> escapedPropertyName, double value) { }

	private void WriteNumberMinimized(ReadOnlySpan<Char> escapedPropertyName, long value) { }

	private void WriteNumberMinimized(ReadOnlySpan<Char> escapedPropertyName, float value) { }

	private void WriteNumberMinimized(ReadOnlySpan<Char> escapedPropertyName, ulong value) { }

	[CLSCompliant(False)]
	public void WriteNumberValue(ulong value) { }

	[CLSCompliant(False)]
	public void WriteNumberValue(uint value) { }

	public void WriteNumberValue(decimal value) { }

	public void WriteNumberValue(long value) { }

	public void WriteNumberValue(int value) { }

	public void WriteNumberValue(double value) { }

	internal void WriteNumberValue(ReadOnlySpan<Byte> utf8FormattedNumber) { }

	public void WriteNumberValue(float value) { }

	internal void WriteNumberValueAsString(double value) { }

	internal void WriteNumberValueAsString(long value) { }

	internal void WriteNumberValueAsString(decimal value) { }

	internal void WriteNumberValueAsString(ulong value) { }

	internal void WriteNumberValueAsString(float value) { }

	internal void WriteNumberValueAsStringUnescaped(ReadOnlySpan<Byte> utf8Value) { }

	private void WriteNumberValueIndented(double value) { }

	private void WriteNumberValueIndented(ulong value) { }

	private void WriteNumberValueIndented(float value) { }

	private void WriteNumberValueIndented(ReadOnlySpan<Byte> utf8Value) { }

	private void WriteNumberValueIndented(decimal value) { }

	private void WriteNumberValueIndented(long value) { }

	private void WriteNumberValueMinimized(ulong value) { }

	private void WriteNumberValueMinimized(long value) { }

	private void WriteNumberValueMinimized(decimal value) { }

	private void WriteNumberValueMinimized(ReadOnlySpan<Byte> utf8Value) { }

	private void WriteNumberValueMinimized(double value) { }

	private void WriteNumberValueMinimized(float value) { }

	internal void WritePropertyName(ulong value) { }

	internal void WritePropertyName(uint value) { }

	internal void WritePropertyName(long value) { }

	internal void WritePropertyName(DateTimeOffset value) { }

	internal void WritePropertyName(bool value) { }

	internal void WritePropertyName(int value) { }

	public void WritePropertyName(JsonEncodedText propertyName) { }

	internal void WritePropertyName(Guid value) { }

	internal void WritePropertyName(float value) { }

	internal void WritePropertyName(double value) { }

	internal void WritePropertyName(decimal value) { }

	[NullableContext(1)]
	public void WritePropertyName(string propertyName) { }

	public void WritePropertyName(ReadOnlySpan<Char> propertyName) { }

	internal void WritePropertyName(DateTime value) { }

	public void WritePropertyName(ReadOnlySpan<Byte> utf8PropertyName) { }

	private void WritePropertyNameHelper(ReadOnlySpan<Byte> utf8PropertyName) { }

	private void WritePropertyNameIndented(ReadOnlySpan<Char> escapedPropertyName, byte token) { }

	private void WritePropertyNameIndented(ReadOnlySpan<Byte> escapedPropertyName, byte token) { }

	private void WritePropertyNameMinimized(ReadOnlySpan<Byte> escapedPropertyName, byte token) { }

	private void WritePropertyNameMinimized(ReadOnlySpan<Char> escapedPropertyName, byte token) { }

	internal void WritePropertyNameSection(ReadOnlySpan<Byte> escapedPropertyNameSection) { }

	private void WritePropertyNameUnescaped(ReadOnlySpan<Byte> utf8PropertyName) { }

	public void WriteRawValue(ReadOnlySpan<Byte> utf8Json, bool skipInputValidation = false) { }

	private void WriteRawValueCore(ReadOnlySpan<Byte> utf8Json, bool skipInputValidation) { }

	private void WriteStart(byte token) { }

	[NullableContext(1)]
	public void WriteStartArray(string propertyName) { }

	public void WriteStartArray() { }

	public void WriteStartArray(ReadOnlySpan<Char> propertyName) { }

	public void WriteStartArray(JsonEncodedText propertyName) { }

	private void WriteStartByOptions(ReadOnlySpan<Byte> utf8PropertyName, byte token) { }

	private void WriteStartByOptions(ReadOnlySpan<Char> propertyName, byte token) { }

	private void WriteStartEscape(ReadOnlySpan<Char> propertyName, byte token) { }

	private void WriteStartEscapeProperty(ReadOnlySpan<Char> propertyName, byte token, int firstEscapeIndexProp) { }

	private void WriteStartHelper(ReadOnlySpan<Byte> utf8PropertyName, byte token) { }

	private void WriteStartIndented(byte token) { }

	private void WriteStartMinimized(byte token) { }

	public void WriteStartObject() { }

	[NullableContext(1)]
	public void WriteStartObject(string propertyName) { }

	public void WriteStartObject(ReadOnlySpan<Char> propertyName) { }

	private void WriteStartSlow(byte token) { }

	public void WriteString(ReadOnlySpan<Char> propertyName, DateTimeOffset value) { }

	[NullableContext(1)]
	public void WriteString(string propertyName, DateTimeOffset value) { }

	[NullableContext(1)]
	public void WriteString(string propertyName, string value) { }

	public void WriteString(ReadOnlySpan<Char> propertyName, ReadOnlySpan<Char> value) { }

	[NullableContext(2)]
	public void WriteString(JsonEncodedText propertyName, string value) { }

	public void WriteString(JsonEncodedText propertyName, ReadOnlySpan<Char> value) { }

	private void WriteStringByOptions(ReadOnlySpan<Byte> utf8Value) { }

	private void WriteStringByOptions(ReadOnlySpan<Char> propertyName, ReadOnlySpan<Char> value) { }

	private void WriteStringByOptions(ReadOnlySpan<Byte> utf8PropertyName, ReadOnlySpan<Char> value) { }

	private void WriteStringByOptions(ReadOnlySpan<Char> propertyName, DateTimeOffset value) { }

	private void WriteStringByOptions(ReadOnlySpan<Char> value) { }

	private void WriteStringByOptionsPropertyName(ReadOnlySpan<Byte> utf8PropertyName) { }

	private void WriteStringByOptionsPropertyName(ReadOnlySpan<Char> propertyName) { }

	private void WriteStringEscape(ReadOnlySpan<Char> propertyName, ReadOnlySpan<Char> value) { }

	private void WriteStringEscape(ReadOnlySpan<Byte> utf8Value) { }

	private void WriteStringEscape(ReadOnlySpan<Char> value) { }

	private void WriteStringEscape(ReadOnlySpan<Char> propertyName, DateTimeOffset value) { }

	private void WriteStringEscapeProperty(ReadOnlySpan<Char> propertyName, int firstEscapeIndexProp) { }

	private void WriteStringEscapeProperty(ReadOnlySpan<Byte> utf8PropertyName, int firstEscapeIndexProp) { }

	private void WriteStringEscapeProperty(ReadOnlySpan<Char> propertyName, DateTimeOffset value, int firstEscapeIndexProp) { }

	private void WriteStringEscapePropertyOrValue(ReadOnlySpan<Char> propertyName, ReadOnlySpan<Char> value, int firstEscapeIndexProp, int firstEscapeIndexVal) { }

	private void WriteStringEscapeValue(ReadOnlySpan<Char> value, int firstEscapeIndexVal) { }

	private void WriteStringEscapeValue(ReadOnlySpan<Byte> utf8Value, int firstEscapeIndexVal) { }

	private void WriteStringEscapeValueOnly(ReadOnlySpan<Byte> escapedPropertyName, ReadOnlySpan<Char> value, int firstEscapeIndex) { }

	private void WriteStringHelperEscapeValue(ReadOnlySpan<Byte> utf8PropertyName, ReadOnlySpan<Char> value) { }

	private void WriteStringIndented(ReadOnlySpan<Char> escapedPropertyName, DateTimeOffset value) { }

	private void WriteStringIndented(ReadOnlySpan<Byte> escapedPropertyName, ReadOnlySpan<Char> escapedValue) { }

	private void WriteStringIndented(ReadOnlySpan<Char> escapedPropertyName, ReadOnlySpan<Char> escapedValue) { }

	private void WriteStringIndented(ReadOnlySpan<Char> escapedValue) { }

	private void WriteStringIndented(ReadOnlySpan<Byte> escapedValue) { }

	private void WriteStringIndentedPropertyName(ReadOnlySpan<Char> escapedPropertyName) { }

	private void WriteStringIndentedPropertyName(ReadOnlySpan<Byte> escapedPropertyName) { }

	private void WriteStringMinimized(ReadOnlySpan<Char> escapedValue) { }

	private void WriteStringMinimized(ReadOnlySpan<Byte> escapedValue) { }

	private void WriteStringMinimized(ReadOnlySpan<Char> escapedPropertyName, ReadOnlySpan<Char> escapedValue) { }

	private void WriteStringMinimized(ReadOnlySpan<Byte> escapedPropertyName, ReadOnlySpan<Char> escapedValue) { }

	private void WriteStringMinimized(ReadOnlySpan<Char> escapedPropertyName, DateTimeOffset value) { }

	private void WriteStringMinimizedPropertyName(ReadOnlySpan<Byte> escapedPropertyName) { }

	private void WriteStringMinimizedPropertyName(ReadOnlySpan<Char> escapedPropertyName) { }

	private void WriteStringPropertyNameSection(ReadOnlySpan<Byte> escapedPropertyNameSection) { }

	[NullableContext(2)]
	public void WriteStringValue(string value) { }

	public void WriteStringValue(JsonEncodedText value) { }

	public void WriteStringValue(DateTimeOffset value) { }

	public void WriteStringValue(ReadOnlySpan<Byte> utf8Value) { }

	public void WriteStringValue(ReadOnlySpan<Char> value) { }

	public void WriteStringValue(Guid value) { }

	public void WriteStringValue(DateTime value) { }

	private void WriteStringValueIndented(DateTime value) { }

	private void WriteStringValueIndented(Guid value) { }

	private void WriteStringValueIndented(DateTimeOffset value) { }

	private void WriteStringValueMinimized(Guid value) { }

	private void WriteStringValueMinimized(DateTime value) { }

	private void WriteStringValueMinimized(DateTimeOffset value) { }

}

