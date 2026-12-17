using System.Buffers;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;

namespace System.Text.Json;

[DebuggerDisplay("{DebuggerDisplay,nq}")]
internal sealed class Utf8JsonWriter : IDisposable, IAsyncDisposable
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CDisposeAsync_003Ed__37 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncValueTaskMethodBuilder _003C_003Et__builder;

		public Utf8JsonWriter _003C_003E4__this;

		private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CFlushAsync_003Ed__38 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public Utf8JsonWriter _003C_003E4__this;

		public CancellationToken cancellationToken;

		private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private static readonly int s_newLineLength;

	private IBufferWriter<byte> _output;

	private Stream _stream;

	private ArrayBufferWriter<byte> _arrayBufferWriter;

	private Memory<byte> _memory;

	private bool _inObject;

	private JsonTokenType _tokenType;

	private BitStack _bitStack;

	private int _currentDepth;

	private JsonWriterOptions _options;

	private static readonly char[] s_singleLineCommentDelimiter;

	public int BytesPending { get; private set; }

	public long BytesCommitted { get; private set; }

	private int Indentation => 0;

	internal JsonTokenType TokenType => JsonTokenType.None;

	public int CurrentDepth => 0;

	public Utf8JsonWriter(IBufferWriter<byte> bufferWriter, JsonWriterOptions options = default(JsonWriterOptions))
	{
	}

	public Utf8JsonWriter(Stream utf8Json, JsonWriterOptions options = default(JsonWriterOptions))
	{
	}

	private void ResetHelper()
	{
	}

	private void CheckNotDisposed()
	{
	}

	public void Flush()
	{
	}

	public void Dispose()
	{
	}

	[AsyncStateMachine(typeof(_003CDisposeAsync_003Ed__37))]
	public ValueTask DisposeAsync()
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CFlushAsync_003Ed__38))]
	public Task FlushAsync(CancellationToken cancellationToken = default(CancellationToken))
	{
		return null;
	}

	public void WriteStartArray()
	{
	}

	public void WriteStartObject()
	{
	}

	private void WriteStart(byte token)
	{
	}

	private void WriteStartMinimized(byte token)
	{
	}

	private void WriteStartSlow(byte token)
	{
	}

	private void ValidateStart()
	{
	}

	private void WriteStartIndented(byte token)
	{
	}

	public void WriteStartArray(JsonEncodedText propertyName)
	{
	}

	private void WriteStartHelper(ReadOnlySpan<byte> utf8PropertyName, byte token)
	{
	}

	private void WriteStartByOptions(ReadOnlySpan<byte> utf8PropertyName, byte token)
	{
	}

	public void WriteStartArray(string propertyName)
	{
	}

	public void WriteStartObject(string propertyName)
	{
	}

	public void WriteStartArray(ReadOnlySpan<char> propertyName)
	{
	}

	public void WriteStartObject(ReadOnlySpan<char> propertyName)
	{
	}

	private void WriteStartEscape(ReadOnlySpan<char> propertyName, byte token)
	{
	}

	private void WriteStartByOptions(ReadOnlySpan<char> propertyName, byte token)
	{
	}

	private void WriteStartEscapeProperty(ReadOnlySpan<char> propertyName, byte token, int firstEscapeIndexProp)
	{
	}

	public void WriteEndArray()
	{
	}

	public void WriteEndObject()
	{
	}

	private void WriteEnd(byte token)
	{
	}

	private void WriteEndMinimized(byte token)
	{
	}

	private void WriteEndSlow(byte token)
	{
	}

	private void ValidateEnd(byte token)
	{
	}

	private void WriteEndIndented(byte token)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private void WriteNewLine(Span<byte> output)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private void UpdateBitStackOnStart(byte token)
	{
	}

	private void Grow(int requiredSize)
	{
	}

	private void FirstCallToGetMemory(int requiredSize)
	{
	}

	private void SetFlagToAddListSeparatorBeforeNextItem()
	{
	}

	internal void WritePropertyName(DateTime value)
	{
	}

	public void WriteString(string propertyName, DateTimeOffset value)
	{
	}

	public void WriteString(ReadOnlySpan<char> propertyName, DateTimeOffset value)
	{
	}

	private void WriteStringEscape(ReadOnlySpan<char> propertyName, DateTimeOffset value)
	{
	}

	private void WriteStringEscapeProperty(ReadOnlySpan<char> propertyName, DateTimeOffset value, int firstEscapeIndexProp)
	{
	}

	private void WriteStringByOptions(ReadOnlySpan<char> propertyName, DateTimeOffset value)
	{
	}

	private void WriteStringMinimized(ReadOnlySpan<char> escapedPropertyName, DateTimeOffset value)
	{
	}

	private void WriteStringIndented(ReadOnlySpan<char> escapedPropertyName, DateTimeOffset value)
	{
	}

	internal void WritePropertyName(DateTimeOffset value)
	{
	}

	internal void WritePropertyName(decimal value)
	{
	}

	public void WriteNumber(string propertyName, double value)
	{
	}

	public void WriteNumber(ReadOnlySpan<char> propertyName, double value)
	{
	}

	private void WriteNumberEscape(ReadOnlySpan<char> propertyName, double value)
	{
	}

	private void WriteNumberEscapeProperty(ReadOnlySpan<char> propertyName, double value, int firstEscapeIndexProp)
	{
	}

	private void WriteNumberByOptions(ReadOnlySpan<char> propertyName, double value)
	{
	}

	private void WriteNumberMinimized(ReadOnlySpan<char> escapedPropertyName, double value)
	{
	}

	private void WriteNumberIndented(ReadOnlySpan<char> escapedPropertyName, double value)
	{
	}

	internal void WritePropertyName(double value)
	{
	}

	public void WriteNumber(string propertyName, float value)
	{
	}

	public void WriteNumber(ReadOnlySpan<char> propertyName, float value)
	{
	}

	private void WriteNumberEscape(ReadOnlySpan<char> propertyName, float value)
	{
	}

	private void WriteNumberEscapeProperty(ReadOnlySpan<char> propertyName, float value, int firstEscapeIndexProp)
	{
	}

	private void WriteNumberByOptions(ReadOnlySpan<char> propertyName, float value)
	{
	}

	private void WriteNumberMinimized(ReadOnlySpan<char> escapedPropertyName, float value)
	{
	}

	private void WriteNumberIndented(ReadOnlySpan<char> escapedPropertyName, float value)
	{
	}

	internal void WritePropertyName(float value)
	{
	}

	internal void WritePropertyName(Guid value)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private void ValidatePropertyNameAndDepth(ReadOnlySpan<char> propertyName)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private void ValidateDepth()
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private void ValidateWritingProperty()
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private void ValidateWritingProperty(byte token)
	{
	}

	private void WritePropertyNameMinimized(ReadOnlySpan<byte> escapedPropertyName, byte token)
	{
	}

	private void WritePropertyNameIndented(ReadOnlySpan<byte> escapedPropertyName, byte token)
	{
	}

	private void WritePropertyNameMinimized(ReadOnlySpan<char> escapedPropertyName, byte token)
	{
	}

	private void WritePropertyNameIndented(ReadOnlySpan<char> escapedPropertyName, byte token)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private void TranscodeAndWrite(ReadOnlySpan<char> escapedPropertyName, Span<byte> output)
	{
	}

	public void WriteNull(JsonEncodedText propertyName)
	{
	}

	internal void WriteNullSection(ReadOnlySpan<byte> escapedPropertyNameSection)
	{
	}

	private void WriteLiteralHelper(ReadOnlySpan<byte> utf8PropertyName, ReadOnlySpan<byte> value)
	{
	}

	public void WriteNull(string propertyName)
	{
	}

	public void WriteNull(ReadOnlySpan<char> propertyName)
	{
	}

	public void WriteBoolean(string propertyName, bool value)
	{
	}

	public void WriteBoolean(ReadOnlySpan<char> propertyName, bool value)
	{
	}

	private void WriteLiteralEscape(ReadOnlySpan<char> propertyName, ReadOnlySpan<byte> value)
	{
	}

	private void WriteLiteralEscapeProperty(ReadOnlySpan<char> propertyName, ReadOnlySpan<byte> value, int firstEscapeIndexProp)
	{
	}

	private void WriteLiteralByOptions(ReadOnlySpan<char> propertyName, ReadOnlySpan<byte> value)
	{
	}

	private void WriteLiteralByOptions(ReadOnlySpan<byte> utf8PropertyName, ReadOnlySpan<byte> value)
	{
	}

	private void WriteLiteralMinimized(ReadOnlySpan<char> escapedPropertyName, ReadOnlySpan<byte> value)
	{
	}

	private void WriteLiteralMinimized(ReadOnlySpan<byte> escapedPropertyName, ReadOnlySpan<byte> value)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private void WriteLiteralSection(ReadOnlySpan<byte> escapedPropertyNameSection, ReadOnlySpan<byte> value)
	{
	}

	private void WriteLiteralIndented(ReadOnlySpan<char> escapedPropertyName, ReadOnlySpan<byte> value)
	{
	}

	private void WriteLiteralIndented(ReadOnlySpan<byte> escapedPropertyName, ReadOnlySpan<byte> value)
	{
	}

	internal void WritePropertyName(bool value)
	{
	}

	public void WriteNumber(string propertyName, long value)
	{
	}

	public void WriteNumber(ReadOnlySpan<char> propertyName, long value)
	{
	}

	public void WriteNumber(string propertyName, int value)
	{
	}

	private void WriteNumberEscape(ReadOnlySpan<char> propertyName, long value)
	{
	}

	private void WriteNumberEscapeProperty(ReadOnlySpan<char> propertyName, long value, int firstEscapeIndexProp)
	{
	}

	private void WriteNumberByOptions(ReadOnlySpan<char> propertyName, long value)
	{
	}

	private void WriteNumberMinimized(ReadOnlySpan<char> escapedPropertyName, long value)
	{
	}

	private void WriteNumberIndented(ReadOnlySpan<char> escapedPropertyName, long value)
	{
	}

	internal void WritePropertyName(int value)
	{
	}

	internal void WritePropertyName(long value)
	{
	}

	public void WritePropertyName(JsonEncodedText propertyName)
	{
	}

	internal void WritePropertyNameSection(ReadOnlySpan<byte> escapedPropertyNameSection)
	{
	}

	private void WritePropertyNameHelper(ReadOnlySpan<byte> utf8PropertyName)
	{
	}

	public void WritePropertyName(string propertyName)
	{
	}

	public void WritePropertyName(ReadOnlySpan<char> propertyName)
	{
	}

	private void WriteStringEscapeProperty(ReadOnlySpan<char> propertyName, int firstEscapeIndexProp)
	{
	}

	private void WriteStringByOptionsPropertyName(ReadOnlySpan<char> propertyName)
	{
	}

	private void WriteStringMinimizedPropertyName(ReadOnlySpan<char> escapedPropertyName)
	{
	}

	private void WriteStringIndentedPropertyName(ReadOnlySpan<char> escapedPropertyName)
	{
	}

	public void WritePropertyName(ReadOnlySpan<byte> utf8PropertyName)
	{
	}

	private void WritePropertyNameUnescaped(ReadOnlySpan<byte> utf8PropertyName)
	{
	}

	private void WriteStringEscapeProperty(ReadOnlySpan<byte> utf8PropertyName, int firstEscapeIndexProp)
	{
	}

	private void WriteStringByOptionsPropertyName(ReadOnlySpan<byte> utf8PropertyName)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private void WriteStringMinimizedPropertyName(ReadOnlySpan<byte> escapedPropertyName)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private void WriteStringPropertyNameSection(ReadOnlySpan<byte> escapedPropertyNameSection)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private void WriteStringIndentedPropertyName(ReadOnlySpan<byte> escapedPropertyName)
	{
	}

	public void WriteString(string propertyName, string? value)
	{
	}

	public void WriteString(ReadOnlySpan<char> propertyName, ReadOnlySpan<char> value)
	{
	}

	public void WriteString(JsonEncodedText propertyName, string? value)
	{
	}

	public void WriteString(JsonEncodedText propertyName, ReadOnlySpan<char> value)
	{
	}

	private void WriteStringHelperEscapeValue(ReadOnlySpan<byte> utf8PropertyName, ReadOnlySpan<char> value)
	{
	}

	private void WriteStringEscapeValueOnly(ReadOnlySpan<byte> escapedPropertyName, ReadOnlySpan<char> value, int firstEscapeIndex)
	{
	}

	private void WriteStringEscape(ReadOnlySpan<char> propertyName, ReadOnlySpan<char> value)
	{
	}

	private void WriteStringEscapePropertyOrValue(ReadOnlySpan<char> propertyName, ReadOnlySpan<char> value, int firstEscapeIndexProp, int firstEscapeIndexVal)
	{
	}

	private void WriteStringByOptions(ReadOnlySpan<char> propertyName, ReadOnlySpan<char> value)
	{
	}

	private void WriteStringByOptions(ReadOnlySpan<byte> utf8PropertyName, ReadOnlySpan<char> value)
	{
	}

	private void WriteStringMinimized(ReadOnlySpan<char> escapedPropertyName, ReadOnlySpan<char> escapedValue)
	{
	}

	private void WriteStringMinimized(ReadOnlySpan<byte> escapedPropertyName, ReadOnlySpan<char> escapedValue)
	{
	}

	private void WriteStringIndented(ReadOnlySpan<char> escapedPropertyName, ReadOnlySpan<char> escapedValue)
	{
	}

	private void WriteStringIndented(ReadOnlySpan<byte> escapedPropertyName, ReadOnlySpan<char> escapedValue)
	{
	}

	[CLSCompliant(false)]
	public void WriteNumber(string propertyName, ulong value)
	{
	}

	[CLSCompliant(false)]
	public void WriteNumber(ReadOnlySpan<char> propertyName, ulong value)
	{
	}

	private void WriteNumberEscape(ReadOnlySpan<char> propertyName, ulong value)
	{
	}

	private void WriteNumberEscapeProperty(ReadOnlySpan<char> propertyName, ulong value, int firstEscapeIndexProp)
	{
	}

	private void WriteNumberByOptions(ReadOnlySpan<char> propertyName, ulong value)
	{
	}

	private void WriteNumberMinimized(ReadOnlySpan<char> escapedPropertyName, ulong value)
	{
	}

	private void WriteNumberIndented(ReadOnlySpan<char> escapedPropertyName, ulong value)
	{
	}

	internal void WritePropertyName(uint value)
	{
	}

	internal void WritePropertyName(ulong value)
	{
	}

	public void WriteBase64StringValue(ReadOnlySpan<byte> bytes)
	{
	}

	private void WriteBase64ByOptions(ReadOnlySpan<byte> bytes)
	{
	}

	private void WriteBase64Minimized(ReadOnlySpan<byte> bytes)
	{
	}

	private void WriteBase64Indented(ReadOnlySpan<byte> bytes)
	{
	}

	public void WriteStringValue(DateTime value)
	{
	}

	private void WriteStringValueMinimized(DateTime value)
	{
	}

	private void WriteStringValueIndented(DateTime value)
	{
	}

	public void WriteStringValue(DateTimeOffset value)
	{
	}

	private void WriteStringValueMinimized(DateTimeOffset value)
	{
	}

	private void WriteStringValueIndented(DateTimeOffset value)
	{
	}

	public void WriteNumberValue(decimal value)
	{
	}

	private void WriteNumberValueMinimized(decimal value)
	{
	}

	private void WriteNumberValueIndented(decimal value)
	{
	}

	internal void WriteNumberValueAsString(decimal value)
	{
	}

	public void WriteNumberValue(double value)
	{
	}

	private void WriteNumberValueMinimized(double value)
	{
	}

	private void WriteNumberValueIndented(double value)
	{
	}

	private static bool TryFormatDouble(double value, Span<byte> destination, out int bytesWritten)
	{
		bytesWritten = default;
		return false;
	}

	internal void WriteNumberValueAsString(double value)
	{
	}

	internal void WriteFloatingPointConstant(double value)
	{
	}

	public void WriteNumberValue(float value)
	{
	}

	private void WriteNumberValueMinimized(float value)
	{
	}

	private void WriteNumberValueIndented(float value)
	{
	}

	private static bool TryFormatSingle(float value, Span<byte> destination, out int bytesWritten)
	{
		bytesWritten = default;
		return false;
	}

	internal void WriteNumberValueAsString(float value)
	{
	}

	internal void WriteFloatingPointConstant(float value)
	{
	}

	internal void WriteNumberValue(ReadOnlySpan<byte> utf8FormattedNumber)
	{
	}

	private void WriteNumberValueMinimized(ReadOnlySpan<byte> utf8Value)
	{
	}

	private void WriteNumberValueIndented(ReadOnlySpan<byte> utf8Value)
	{
	}

	public void WriteStringValue(Guid value)
	{
	}

	private void WriteStringValueMinimized(Guid value)
	{
	}

	private void WriteStringValueIndented(Guid value)
	{
	}

	private void ValidateWritingValue()
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private void Base64EncodeAndWrite(ReadOnlySpan<byte> bytes, Span<byte> output, int encodingLength)
	{
	}

	public void WriteNullValue()
	{
	}

	public void WriteBooleanValue(bool value)
	{
	}

	private void WriteLiteralByOptions(ReadOnlySpan<byte> utf8Value)
	{
	}

	private void WriteLiteralMinimized(ReadOnlySpan<byte> utf8Value)
	{
	}

	private void WriteLiteralIndented(ReadOnlySpan<byte> utf8Value)
	{
	}

	public void WriteRawValue(ReadOnlySpan<byte> utf8Json, bool skipInputValidation = false)
	{
	}

	private void WriteRawValueCore(ReadOnlySpan<byte> utf8Json, bool skipInputValidation)
	{
	}

	public void WriteNumberValue(int value)
	{
	}

	public void WriteNumberValue(long value)
	{
	}

	private void WriteNumberValueMinimized(long value)
	{
	}

	private void WriteNumberValueIndented(long value)
	{
	}

	internal void WriteNumberValueAsString(long value)
	{
	}

	public void WriteStringValue(JsonEncodedText value)
	{
	}

	public void WriteStringValue(string? value)
	{
	}

	public void WriteStringValue(ReadOnlySpan<char> value)
	{
	}

	private void WriteStringEscape(ReadOnlySpan<char> value)
	{
	}

	private void WriteStringByOptions(ReadOnlySpan<char> value)
	{
	}

	private void WriteStringMinimized(ReadOnlySpan<char> escapedValue)
	{
	}

	private void WriteStringIndented(ReadOnlySpan<char> escapedValue)
	{
	}

	private void WriteStringEscapeValue(ReadOnlySpan<char> value, int firstEscapeIndexVal)
	{
	}

	public void WriteStringValue(ReadOnlySpan<byte> utf8Value)
	{
	}

	private void WriteStringEscape(ReadOnlySpan<byte> utf8Value)
	{
	}

	private void WriteStringByOptions(ReadOnlySpan<byte> utf8Value)
	{
	}

	private void WriteStringMinimized(ReadOnlySpan<byte> escapedValue)
	{
	}

	private void WriteStringIndented(ReadOnlySpan<byte> escapedValue)
	{
	}

	private void WriteStringEscapeValue(ReadOnlySpan<byte> utf8Value, int firstEscapeIndexVal)
	{
	}

	internal void WriteNumberValueAsStringUnescaped(ReadOnlySpan<byte> utf8Value)
	{
	}

	[CLSCompliant(false)]
	public void WriteNumberValue(uint value)
	{
	}

	[CLSCompliant(false)]
	public void WriteNumberValue(ulong value)
	{
	}

	private void WriteNumberValueMinimized(ulong value)
	{
	}

	private void WriteNumberValueIndented(ulong value)
	{
	}

	internal void WriteNumberValueAsString(ulong value)
	{
	}
}
