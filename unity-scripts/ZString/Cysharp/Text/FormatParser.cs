using System;
using System.Runtime.CompilerServices;

namespace Cysharp.Text;

internal static class FormatParser
{
	public readonly ref struct ParseResult(int index, ReadOnlySpan<char> formatString, int lastIndex, int alignment)
	{
		public readonly int Index = 0;

		public readonly ReadOnlySpan<char> FormatString = default;

		public readonly int LastIndex = 0;

		public readonly int Alignment = 0;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static ParserScanResult ScanFormatString(string format, ref int i)
	{
		return ParserScanResult.BraceOpen;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static bool IsDigit(char c)
	{
		return false;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static ParseResult Parse(string format, int i)
	{
		return default;
	}
}
