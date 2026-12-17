namespace Cysharp.Text;

internal static class FormatParser
{
	[IsByRefLike]
	[IsReadOnly]
	[Obsolete("Types with embedded references are not supported in this version of your compiler.", True)]
	internal struct ParseResult
	{
		public readonly int Index; //Field offset: 0x0
		public readonly ReadOnlySpan<Char> FormatString; //Field offset: 0x8
		public readonly int LastIndex; //Field offset: 0x18
		public readonly int Alignment; //Field offset: 0x1C

		public ParseResult(int index, ReadOnlySpan<Char> formatString, int lastIndex, int alignment) { }

	}


	private static bool IsDigit(char c) { }

	[NullableContext(1)]
	public static ParseResult Parse(string format, int i) { }

	[NullableContext(1)]
	public static ParserScanResult ScanFormatString(string format, ref int i) { }

}

