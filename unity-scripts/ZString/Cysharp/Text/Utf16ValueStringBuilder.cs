using System;
using System.Buffers;
using System.Runtime.CompilerServices;

namespace Cysharp.Text;

public struct Utf16ValueStringBuilder : IDisposable, IBufferWriter<char>
{
	public delegate bool TryFormat<T>(T value, Span<char> destination, out int charsWritten, ReadOnlySpan<char> format);

	public static class FormatterCache<T>
	{
		public static TryFormat<T> TryFormatDelegate;

		static FormatterCache()
		{
		}

		private static bool TryFormatString(T value, Span<char> dest, out int written, ReadOnlySpan<char> format)
		{
			written = default;
			return false;
		}

		private static bool TryFormatDefault(T value, Span<char> dest, out int written, ReadOnlySpan<char> format)
		{
			written = default;
			return false;
		}
	}

	private static char newLine1;

	private static char newLine2;

	private static bool crlf;

	[ThreadStatic]
	private static char[]? scratchBuffer;

	[ThreadStatic]
	internal static bool scratchBufferUsed;

	private char[]? buffer = null;

	private int index = 0;

	private bool disposeImmediately = false;

	public void AppendFormat<T1>(string format, T1 arg1) where T1 : notnull
	{
	}

	public void AppendFormat<T1, T2>(string format, T1 arg1, T2 arg2) where T1 : notnull where T2 : notnull
	{
	}

	public void AppendFormat<T1, T2, T3>(string format, T1 arg1, T2 arg2, T3 arg3) where T1 : notnull where T2 : notnull where T3 : notnull
	{
	}

	public void AppendFormat<T1, T2, T3, T4>(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4) where T1 : notnull where T2 : notnull where T3 : notnull where T4 : notnull
	{
	}

	public void AppendFormat<T1, T2, T3, T4, T5>(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5) where T1 : notnull where T2 : notnull where T3 : notnull where T4 : notnull where T5 : notnull
	{
	}

	public void AppendFormat<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10) where T1 : notnull where T2 : notnull where T3 : notnull where T4 : notnull where T5 : notnull where T6 : notnull where T7 : notnull where T8 : notnull where T9 : notnull where T10 : notnull
	{
	}

	private static object CreateFormatter(Type type)
	{
		return null;
	}

	static Utf16ValueStringBuilder()
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public Utf16ValueStringBuilder(bool disposeImmediately)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void Dispose()
	{
	}

	public void Grow(int sizeHint)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void Append(char value, int repeatCount)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void Append(string value)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void Append(string value, int startIndex, int count)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void Append(ReadOnlySpan<char> value)
	{
	}

	public override string ToString()
	{
		return null;
	}

	public Span<char> GetSpan(int sizeHint)
	{
		return default;
	}

	public void Advance(int count)
	{
	}

	private void ThrowArgumentException(string paramName)
	{
	}

	private static void ThrowFormatException()
	{
	}

	private void AppendFormatInternal<T>(T arg, int width, ReadOnlySpan<char> format, string argName) where T : notnull
	{
	}

	private static void ThrowNestedException()
	{
	}

	private static TryFormat<T?> CreateNullableFormatter<T>() where T : struct
	{
		return null;
	}
}
