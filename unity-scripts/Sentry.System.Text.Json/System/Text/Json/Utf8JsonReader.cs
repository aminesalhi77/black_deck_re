using System.Buffers;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace System.Text.Json;

[DebuggerDisplay("{DebuggerDisplay,nq}")]
internal ref struct Utf8JsonReader
{
	private readonly struct PartialStateForRollback(long totalConsumed, long bytePositionInLine, int consumed, SequencePosition currentPosition)
	{
		public readonly long _prevTotalConsumed = 0L;

		public readonly long _prevBytePositionInLine = 0L;

		public readonly int _prevConsumed = 0;

		public readonly SequencePosition _prevCurrentPosition = default;

		public SequencePosition GetStartPosition(int offset = 0)
		{
			return default;
		}
	}

	private ReadOnlySpan<byte> _buffer = default;

	private readonly bool _isFinalBlock = false;

	private readonly bool _isInputSequence = false;

	private long _lineNumber = 0L;

	private long _bytePositionInLine = 0L;

	private int _consumed = 0;

	private bool _inObject = false;

	private bool _isNotPrimitive = false;

	private JsonTokenType _tokenType = JsonTokenType.None;

	private JsonTokenType _previousTokenType = JsonTokenType.None;

	private JsonReaderOptions _readerOptions = default;

	private BitStack _bitStack = default;

	private long _totalConsumed = 0L;

	private bool _isLastSegment = false;

	internal bool _stringHasEscaping = false;

	private readonly bool _isMultiSegment = false;

	private bool _trailingCommaBeforeComment = false;

	private SequencePosition _nextPosition = default;

	private SequencePosition _currentPosition = default;

	private readonly ReadOnlySequence<byte> _sequence = default;

	private bool IsLastSpan => false;

	public ReadOnlySpan<byte> ValueSpan { get; private set; } = default;

	public long BytesConsumed => 0L;

	public long TokenStartIndex { get; private set; } = 0L;

	internal bool IsInArray => false;

	public JsonTokenType TokenType => JsonTokenType.None;

	public bool HasValueSequence { get; private set; } = false;

	private ReadOnlySequence<byte> ValueSequence { set; }

	public JsonReaderState CurrentState => default;

	public Utf8JsonReader(ReadOnlySpan<byte> jsonData, bool isFinalBlock, JsonReaderState state)
	{
	}

	public Utf8JsonReader(ReadOnlySpan<byte> jsonData, JsonReaderOptions options = default(JsonReaderOptions))
	{
	}

	public bool Read()
	{
		return false;
	}

	private void StartObject()
	{
	}

	private void EndObject()
	{
	}

	private void StartArray()
	{
	}

	private void EndArray()
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private void UpdateBitStackOnEndToken()
	{
	}

	private bool ReadSingleSegment()
	{
		return false;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private bool HasMoreData()
	{
		return false;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private bool HasMoreData(ExceptionResource resource)
	{
		return false;
	}

	private bool ReadFirstToken(byte first)
	{
		return false;
	}

	private void SkipWhiteSpace()
	{
	}

	private bool ConsumeValue(byte marker)
	{
		return false;
	}

	private bool ConsumeLiteral(ReadOnlySpan<byte> literal, JsonTokenType tokenType)
	{
		return false;
	}

	private bool CheckLiteral(ReadOnlySpan<byte> span, ReadOnlySpan<byte> literal)
	{
		return false;
	}

	private void ThrowInvalidLiteral(ReadOnlySpan<byte> span)
	{
	}

	private bool ConsumeNumber()
	{
		return false;
	}

	private bool ConsumePropertyName()
	{
		return false;
	}

	private bool ConsumeString()
	{
		return false;
	}

	private bool ConsumeStringAndValidate(ReadOnlySpan<byte> data, int idx)
	{
		return false;
	}

	private bool ValidateHexDigits(ReadOnlySpan<byte> data, int idx)
	{
		return false;
	}

	private bool TryGetNumber(ReadOnlySpan<byte> data, out int consumed)
	{
		consumed = default;
		return false;
	}

	private ConsumeNumberResult ConsumeNegativeSign(ref ReadOnlySpan<byte> data, ref int i)
	{
		return ConsumeNumberResult.Success;
	}

	private ConsumeNumberResult ConsumeZero(ref ReadOnlySpan<byte> data, ref int i)
	{
		return ConsumeNumberResult.Success;
	}

	private ConsumeNumberResult ConsumeIntegerDigits(ref ReadOnlySpan<byte> data, ref int i)
	{
		return ConsumeNumberResult.Success;
	}

	private ConsumeNumberResult ConsumeDecimalDigits(ref ReadOnlySpan<byte> data, ref int i)
	{
		return ConsumeNumberResult.Success;
	}

	private ConsumeNumberResult ConsumeSign(ref ReadOnlySpan<byte> data, ref int i)
	{
		return ConsumeNumberResult.Success;
	}

	private bool ConsumeNextTokenOrRollback(byte marker)
	{
		return false;
	}

	private ConsumeTokenResult ConsumeNextToken(byte marker)
	{
		return ConsumeTokenResult.Success;
	}

	private ConsumeTokenResult ConsumeNextTokenFromLastNonCommentToken()
	{
		return ConsumeTokenResult.Success;
	}

	private bool SkipAllComments(ref byte marker)
	{
		return false;
	}

	private bool SkipAllComments(ref byte marker, ExceptionResource resource)
	{
		return false;
	}

	private ConsumeTokenResult ConsumeNextTokenUntilAfterAllCommentsAreSkipped(byte marker)
	{
		return ConsumeTokenResult.Success;
	}

	private bool SkipComment()
	{
		return false;
	}

	private bool SkipSingleLineComment(ReadOnlySpan<byte> localBuffer, out int idx)
	{
		idx = default;
		return false;
	}

	private int FindLineSeparator(ReadOnlySpan<byte> localBuffer)
	{
		return 0;
	}

	private void ThrowOnDangerousLineSeparator(ReadOnlySpan<byte> localBuffer)
	{
	}

	private bool SkipMultiLineComment(ReadOnlySpan<byte> localBuffer, out int idx)
	{
		idx = default;
		return false;
	}

	private bool ConsumeComment()
	{
		return false;
	}

	private bool ConsumeSingleLineComment(ReadOnlySpan<byte> localBuffer, int previousConsumed)
	{
		return false;
	}

	private bool ConsumeMultiLineComment(ReadOnlySpan<byte> localBuffer, int previousConsumed)
	{
		return false;
	}

	private bool ReadMultiSegment()
	{
		return false;
	}

	private bool ValidateStateAtEndOfData()
	{
		return false;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private bool HasMoreDataMultiSegment()
	{
		return false;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private bool HasMoreDataMultiSegment(ExceptionResource resource)
	{
		return false;
	}

	private bool GetNextSpan()
	{
		return false;
	}

	private bool ReadFirstTokenMultiSegment(byte first)
	{
		return false;
	}

	private void SkipWhiteSpaceMultiSegment()
	{
	}

	private bool ConsumeValueMultiSegment(byte marker)
	{
		return false;
	}

	private bool ConsumeLiteralMultiSegment(ReadOnlySpan<byte> literal, JsonTokenType tokenType)
	{
		return false;
	}

	private bool CheckLiteralMultiSegment(ReadOnlySpan<byte> span, ReadOnlySpan<byte> literal, out int consumed)
	{
		consumed = default;
		return false;
	}

	private int FindMismatch(ReadOnlySpan<byte> span, ReadOnlySpan<byte> literal)
	{
		return 0;
	}

	private JsonException GetInvalidLiteralMultiSegment(ReadOnlySpan<byte> span)
	{
		return null;
	}

	private bool ConsumeNumberMultiSegment()
	{
		return false;
	}

	private bool ConsumePropertyNameMultiSegment()
	{
		return false;
	}

	private bool ConsumeStringMultiSegment()
	{
		return false;
	}

	private bool ConsumeStringNextSegment()
	{
		return false;
	}

	private bool ConsumeStringAndValidateMultiSegment(ReadOnlySpan<byte> data, int idx)
	{
		return false;
	}

	private void RollBackState(in PartialStateForRollback state, bool isError = false)
	{
	}

	private bool TryGetNumberMultiSegment(ReadOnlySpan<byte> data, out int consumed)
	{
		consumed = default;
		return false;
	}

	private ConsumeNumberResult ConsumeNegativeSignMultiSegment(ref ReadOnlySpan<byte> data, ref int i, in PartialStateForRollback rollBackState)
	{
		return ConsumeNumberResult.Success;
	}

	private ConsumeNumberResult ConsumeZeroMultiSegment(ref ReadOnlySpan<byte> data, ref int i, in PartialStateForRollback rollBackState)
	{
		return ConsumeNumberResult.Success;
	}

	private ConsumeNumberResult ConsumeIntegerDigitsMultiSegment(ref ReadOnlySpan<byte> data, ref int i)
	{
		return ConsumeNumberResult.Success;
	}

	private ConsumeNumberResult ConsumeDecimalDigitsMultiSegment(ref ReadOnlySpan<byte> data, ref int i, in PartialStateForRollback rollBackState)
	{
		return ConsumeNumberResult.Success;
	}

	private ConsumeNumberResult ConsumeSignMultiSegment(ref ReadOnlySpan<byte> data, ref int i, in PartialStateForRollback rollBackState)
	{
		return ConsumeNumberResult.Success;
	}

	private bool ConsumeNextTokenOrRollbackMultiSegment(byte marker)
	{
		return false;
	}

	private ConsumeTokenResult ConsumeNextTokenMultiSegment(byte marker)
	{
		return ConsumeTokenResult.Success;
	}

	private ConsumeTokenResult ConsumeNextTokenFromLastNonCommentTokenMultiSegment()
	{
		return ConsumeTokenResult.Success;
	}

	private bool SkipAllCommentsMultiSegment(ref byte marker)
	{
		return false;
	}

	private bool SkipAllCommentsMultiSegment(ref byte marker, ExceptionResource resource)
	{
		return false;
	}

	private ConsumeTokenResult ConsumeNextTokenUntilAfterAllCommentsAreSkippedMultiSegment(byte marker)
	{
		return ConsumeTokenResult.Success;
	}

	private bool SkipOrConsumeCommentMultiSegmentWithRollback()
	{
		return false;
	}

	private bool SkipCommentMultiSegment(out int tailBytesToIgnore)
	{
		tailBytesToIgnore = default;
		return false;
	}

	private bool SkipSingleLineCommentMultiSegment(ReadOnlySpan<byte> localBuffer, out int tailBytesToSkip)
	{
		tailBytesToSkip = default;
		return false;
	}

	private int FindLineSeparatorMultiSegment(ReadOnlySpan<byte> localBuffer, ref int dangerousLineSeparatorBytesConsumed)
	{
		return 0;
	}

	private void ThrowOnDangerousLineSeparatorMultiSegment(ReadOnlySpan<byte> localBuffer, ref int dangerousLineSeparatorBytesConsumed)
	{
	}

	private bool SkipMultiLineCommentMultiSegment(ReadOnlySpan<byte> localBuffer)
	{
		return false;
	}

	private PartialStateForRollback CaptureState()
	{
		return default;
	}
}
