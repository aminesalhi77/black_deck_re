namespace System.Text.Json;

[DebuggerDisplay("{DebuggerDisplay,nq}")]
[IsByRefLike]
[Obsolete("Types with embedded references are not supported in this version of your compiler.", True)]
internal struct Utf8JsonReader
{
	[IsReadOnly]
	private struct PartialStateForRollback
	{
		public readonly long _prevTotalConsumed; //Field offset: 0x0
		public readonly long _prevBytePositionInLine; //Field offset: 0x8
		public readonly int _prevConsumed; //Field offset: 0x10
		public readonly SequencePosition _prevCurrentPosition; //Field offset: 0x18

		public PartialStateForRollback(long totalConsumed, long bytePositionInLine, int consumed, SequencePosition currentPosition) { }

		public SequencePosition GetStartPosition(int offset = 0) { }

	}

	private ReadOnlySpan<Byte> _buffer; //Field offset: 0x0
	private readonly bool _isFinalBlock; //Field offset: 0x18
	private readonly bool _isInputSequence; //Field offset: 0x19
	private long _lineNumber; //Field offset: 0x20
	private long _bytePositionInLine; //Field offset: 0x28
	private int _consumed; //Field offset: 0x30
	private bool _inObject; //Field offset: 0x34
	private bool _isNotPrimitive; //Field offset: 0x35
	private JsonTokenType _tokenType; //Field offset: 0x36
	private JsonTokenType _previousTokenType; //Field offset: 0x37
	private JsonReaderOptions _readerOptions; //Field offset: 0x38
	private BitStack _bitStack; //Field offset: 0x40
	private long _totalConsumed; //Field offset: 0x58
	private bool _isLastSegment; //Field offset: 0x60
	internal bool _stringHasEscaping; //Field offset: 0x61
	private readonly bool _isMultiSegment; //Field offset: 0x62
	private bool _trailingCommaBeforeComment; //Field offset: 0x63
	private SequencePosition _nextPosition; //Field offset: 0x68
	private SequencePosition _currentPosition; //Field offset: 0x78
	private readonly ReadOnlySequence<Byte> _sequence; //Field offset: 0x88
	[CompilerGenerated]
	private ReadOnlySpan<Byte> <ValueSpan>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private long <TokenStartIndex>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	private bool <HasValueSequence>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	private ReadOnlySequence<Byte> <ValueSequence>k__BackingField; //Field offset: 0xD0

	public long BytesConsumed
	{
		 get { } //Length: 16
	}

	public JsonReaderState CurrentState
	{
		 get { } //Length: 152
	}

	public private bool HasValueSequence
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	internal bool IsInArray
	{
		internal get { } //Length: 16
	}

	private bool IsLastSpan
	{
		private get { } //Length: 48
	}

	public private long TokenStartIndex
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public JsonTokenType TokenType
	{
		 get { } //Length: 8
	}

	private ReadOnlySequence<Byte> ValueSequence
	{
		[CompilerGenerated]
		private set { } //Length: 24
	}

	public private ReadOnlySpan<Byte> ValueSpan
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 20
		[CompilerGenerated]
		private set { } //Length: 32
	}

	public Utf8JsonReader(ReadOnlySpan<Byte> jsonData, JsonReaderOptions options = null) { }

	public Utf8JsonReader(ReadOnlySpan<Byte> jsonData, bool isFinalBlock, JsonReaderState state) { }

	private PartialStateForRollback CaptureState() { }

	private bool CheckLiteral(ReadOnlySpan<Byte> span, ReadOnlySpan<Byte> literal) { }

	private bool CheckLiteralMultiSegment(ReadOnlySpan<Byte> span, ReadOnlySpan<Byte> literal, out int consumed) { }

	private bool ConsumeComment() { }

	private ConsumeNumberResult ConsumeDecimalDigits(ref ReadOnlySpan<Byte>& data, ref int i) { }

	private ConsumeNumberResult ConsumeDecimalDigitsMultiSegment(ref ReadOnlySpan<Byte>& data, ref int i, in PartialStateForRollback rollBackState) { }

	private ConsumeNumberResult ConsumeIntegerDigits(ref ReadOnlySpan<Byte>& data, ref int i) { }

	private ConsumeNumberResult ConsumeIntegerDigitsMultiSegment(ref ReadOnlySpan<Byte>& data, ref int i) { }

	private bool ConsumeLiteral(ReadOnlySpan<Byte> literal, JsonTokenType tokenType) { }

	private bool ConsumeLiteralMultiSegment(ReadOnlySpan<Byte> literal, JsonTokenType tokenType) { }

	private bool ConsumeMultiLineComment(ReadOnlySpan<Byte> localBuffer, int previousConsumed) { }

	private ConsumeNumberResult ConsumeNegativeSign(ref ReadOnlySpan<Byte>& data, ref int i) { }

	private ConsumeNumberResult ConsumeNegativeSignMultiSegment(ref ReadOnlySpan<Byte>& data, ref int i, in PartialStateForRollback rollBackState) { }

	private ConsumeTokenResult ConsumeNextToken(byte marker) { }

	private ConsumeTokenResult ConsumeNextTokenFromLastNonCommentToken() { }

	private ConsumeTokenResult ConsumeNextTokenFromLastNonCommentTokenMultiSegment() { }

	private ConsumeTokenResult ConsumeNextTokenMultiSegment(byte marker) { }

	private bool ConsumeNextTokenOrRollback(byte marker) { }

	private bool ConsumeNextTokenOrRollbackMultiSegment(byte marker) { }

	private ConsumeTokenResult ConsumeNextTokenUntilAfterAllCommentsAreSkipped(byte marker) { }

	private ConsumeTokenResult ConsumeNextTokenUntilAfterAllCommentsAreSkippedMultiSegment(byte marker) { }

	private bool ConsumeNumber() { }

	private bool ConsumeNumberMultiSegment() { }

	private bool ConsumePropertyName() { }

	private bool ConsumePropertyNameMultiSegment() { }

	private ConsumeNumberResult ConsumeSign(ref ReadOnlySpan<Byte>& data, ref int i) { }

	private ConsumeNumberResult ConsumeSignMultiSegment(ref ReadOnlySpan<Byte>& data, ref int i, in PartialStateForRollback rollBackState) { }

	private bool ConsumeSingleLineComment(ReadOnlySpan<Byte> localBuffer, int previousConsumed) { }

	private bool ConsumeString() { }

	private bool ConsumeStringAndValidate(ReadOnlySpan<Byte> data, int idx) { }

	private bool ConsumeStringAndValidateMultiSegment(ReadOnlySpan<Byte> data, int idx) { }

	private bool ConsumeStringMultiSegment() { }

	private bool ConsumeStringNextSegment() { }

	private bool ConsumeValue(byte marker) { }

	private bool ConsumeValueMultiSegment(byte marker) { }

	private ConsumeNumberResult ConsumeZero(ref ReadOnlySpan<Byte>& data, ref int i) { }

	private ConsumeNumberResult ConsumeZeroMultiSegment(ref ReadOnlySpan<Byte>& data, ref int i, in PartialStateForRollback rollBackState) { }

	private void EndArray() { }

	private void EndObject() { }

	private int FindLineSeparator(ReadOnlySpan<Byte> localBuffer) { }

	private int FindLineSeparatorMultiSegment(ReadOnlySpan<Byte> localBuffer, ref int dangerousLineSeparatorBytesConsumed) { }

	private int FindMismatch(ReadOnlySpan<Byte> span, ReadOnlySpan<Byte> literal) { }

	public long get_BytesConsumed() { }

	public JsonReaderState get_CurrentState() { }

	[CompilerGenerated]
	[IsReadOnly]
	public bool get_HasValueSequence() { }

	internal bool get_IsInArray() { }

	private bool get_IsLastSpan() { }

	[CompilerGenerated]
	[IsReadOnly]
	public long get_TokenStartIndex() { }

	public JsonTokenType get_TokenType() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ReadOnlySpan<Byte> get_ValueSpan() { }

	private JsonException GetInvalidLiteralMultiSegment(ReadOnlySpan<Byte> span) { }

	private bool GetNextSpan() { }

	private bool HasMoreData() { }

	private bool HasMoreData(ExceptionResource resource) { }

	private bool HasMoreDataMultiSegment() { }

	private bool HasMoreDataMultiSegment(ExceptionResource resource) { }

	public bool Read() { }

	private bool ReadFirstToken(byte first) { }

	private bool ReadFirstTokenMultiSegment(byte first) { }

	private bool ReadMultiSegment() { }

	private bool ReadSingleSegment() { }

	private void RollBackState(in PartialStateForRollback state, bool isError = false) { }

	[CompilerGenerated]
	private void set_HasValueSequence(bool value) { }

	[CompilerGenerated]
	private void set_TokenStartIndex(long value) { }

	[CompilerGenerated]
	private void set_ValueSequence(ReadOnlySequence<Byte> value) { }

	[CompilerGenerated]
	private void set_ValueSpan(ReadOnlySpan<Byte> value) { }

	private bool SkipAllComments(ref byte marker, ExceptionResource resource) { }

	private bool SkipAllComments(ref byte marker) { }

	private bool SkipAllCommentsMultiSegment(ref byte marker) { }

	private bool SkipAllCommentsMultiSegment(ref byte marker, ExceptionResource resource) { }

	private bool SkipComment() { }

	private bool SkipCommentMultiSegment(out int tailBytesToIgnore) { }

	private bool SkipMultiLineComment(ReadOnlySpan<Byte> localBuffer, out int idx) { }

	private bool SkipMultiLineCommentMultiSegment(ReadOnlySpan<Byte> localBuffer) { }

	private bool SkipOrConsumeCommentMultiSegmentWithRollback() { }

	private bool SkipSingleLineComment(ReadOnlySpan<Byte> localBuffer, out int idx) { }

	private bool SkipSingleLineCommentMultiSegment(ReadOnlySpan<Byte> localBuffer, out int tailBytesToSkip) { }

	private void SkipWhiteSpace() { }

	private void SkipWhiteSpaceMultiSegment() { }

	private void StartArray() { }

	private void StartObject() { }

	private void ThrowInvalidLiteral(ReadOnlySpan<Byte> span) { }

	private void ThrowOnDangerousLineSeparator(ReadOnlySpan<Byte> localBuffer) { }

	private void ThrowOnDangerousLineSeparatorMultiSegment(ReadOnlySpan<Byte> localBuffer, ref int dangerousLineSeparatorBytesConsumed) { }

	private bool TryGetNumber(ReadOnlySpan<Byte> data, out int consumed) { }

	private bool TryGetNumberMultiSegment(ReadOnlySpan<Byte> data, out int consumed) { }

	private void UpdateBitStackOnEndToken() { }

	private bool ValidateHexDigits(ReadOnlySpan<Byte> data, int idx) { }

	private bool ValidateStateAtEndOfData() { }

}

