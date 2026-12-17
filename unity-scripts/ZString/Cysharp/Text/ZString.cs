using System;
using System.Buffers;
using System.Runtime.CompilerServices;
using System.Text;

namespace Cysharp.Text;

public static class ZString
{
	private static Encoding UTF8NoBom;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static void AppendChars<TBufferWriter>(ref TBufferWriter sb, ReadOnlySpan<char> chars) where TBufferWriter : IBufferWriter<byte>
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static string Format<T1>(string format, T1 arg1) where T1 : notnull
	{
		return null;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static string Format<T1, T2>(string format, T1 arg1, T2 arg2) where T1 : notnull where T2 : notnull
	{
		return null;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static string Format<T1, T2, T3>(string format, T1 arg1, T2 arg2, T3 arg3) where T1 : notnull where T2 : notnull where T3 : notnull
	{
		return null;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static string Format<T1, T2, T3, T4>(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4) where T1 : notnull where T2 : notnull where T3 : notnull where T4 : notnull
	{
		return null;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static string Format<T1, T2, T3, T4, T5>(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5) where T1 : notnull where T2 : notnull where T3 : notnull where T4 : notnull where T5 : notnull
	{
		return null;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static string Format<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10) where T1 : notnull where T2 : notnull where T3 : notnull where T4 : notnull where T5 : notnull where T6 : notnull where T7 : notnull where T8 : notnull where T9 : notnull where T10 : notnull
	{
		return null;
	}
}
