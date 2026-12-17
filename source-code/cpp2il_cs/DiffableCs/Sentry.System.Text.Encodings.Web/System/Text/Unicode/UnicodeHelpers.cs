namespace System.Text.Unicode;

internal static class UnicodeHelpers
{

	private static ReadOnlySpan<Byte> DefinedCharsBitmapSpan
	{
		private get { } //Length: 116
	}

	private static ReadOnlySpan<Byte> get_DefinedCharsBitmapSpan() { }

	internal static ReadOnlySpan<Byte> GetDefinedBmpCodePointsBitmapLittleEndian() { }

	internal static void GetUtf16SurrogatePairFromAstralScalarValue(uint scalar, out char highSurrogate, out char lowSurrogate) { }

	internal static int GetUtf8RepresentationForScalarValue(uint scalar) { }

}

