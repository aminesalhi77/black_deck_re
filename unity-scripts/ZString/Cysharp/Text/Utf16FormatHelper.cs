using System;
using System.Buffers;
using System.Runtime.CompilerServices;

namespace Cysharp.Text;

internal static class Utf16FormatHelper
{
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void FormatTo<TBufferWriter, T>(ref TBufferWriter sb, T arg, int width, ReadOnlySpan<char> format, string argName) where TBufferWriter : notnull, IBufferWriter<char> where T : notnull
	{
	}

	private static void FormatToRightJustify<TBufferWriter, T>(ref TBufferWriter sb, T arg, int width, ReadOnlySpan<char> format, string argName) where TBufferWriter : notnull, IBufferWriter<char> where T : notnull
	{
	}
}
