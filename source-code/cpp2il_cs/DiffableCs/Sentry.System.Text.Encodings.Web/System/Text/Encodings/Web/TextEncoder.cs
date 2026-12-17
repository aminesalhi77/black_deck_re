namespace System.Text.Encodings.Web;

internal abstract class TextEncoder
{

	protected TextEncoder() { }

	public override OperationStatus Encode(ReadOnlySpan<Char> source, Span<Char> destination, out int charsConsumed, out int charsWritten, bool isFinalBlock = true) { }

	override OperationStatus EncodeCore(ReadOnlySpan<Char> source, Span<Char> destination, out int charsConsumed, out int charsWritten, bool isFinalBlock) { }

	public override OperationStatus EncodeUtf8(ReadOnlySpan<Byte> utf8Source, Span<Byte> utf8Destination, out int bytesConsumed, out int bytesWritten, bool isFinalBlock = true) { }

	override OperationStatus EncodeUtf8Core(ReadOnlySpan<Byte> utf8Source, Span<Byte> utf8Destination, out int bytesConsumed, out int bytesWritten, bool isFinalBlock) { }

	[CLSCompliant(False)]
	[EditorBrowsable(EditorBrowsableState::Never (1))]
	public abstract int FindFirstCharacterToEncode(Char* text, int textLength) { }

	override int FindFirstCharacterToEncode(ReadOnlySpan<Char> text) { }

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	public override int FindFirstCharacterToEncodeUtf8(ReadOnlySpan<Byte> utf8Text) { }

	[DoesNotReturn]
	private static void ThrowArgumentException_MaxOutputCharsPerInputChar() { }

	[CLSCompliant(False)]
	[EditorBrowsable(EditorBrowsableState::Never (1))]
	public abstract bool TryEncodeUnicodeScalar(int unicodeScalar, Char* buffer, int bufferLength, out int numberOfCharactersWritten) { }

	private bool TryEncodeUnicodeScalar(uint unicodeScalar, Span<Char> buffer, out int charsWritten) { }

	private bool TryEncodeUnicodeScalarUtf8(uint unicodeScalar, Span<Char> utf16ScratchBuffer, Span<Byte> utf8Destination, out int bytesWritten) { }

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	public abstract bool WillEncode(int unicodeScalar) { }

}

