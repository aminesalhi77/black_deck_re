using System;
using System.Buffers;
using System.Runtime.CompilerServices;
using System.Text;

namespace Cysharp.Text;

public struct Utf8ValueStringBuilder : IDisposable, IBufferWriter<byte>
{
	public delegate bool TryFormat<T>(T value, Span<byte> destination, out int written, StandardFormat format);

	public static class FormatterCache<T>
	{
		public static TryFormat<T> TryFormatDelegate;

		static FormatterCache()
		{
		}

		private static bool TryFormatDefault(T value, Span<byte> dest, out int written, StandardFormat format)
		{
			written = default;
			return false;
		}
	}

	private static Encoding UTF8NoBom;

	private static byte newLine1;

	private static byte newLine2;

	private static bool crlf;

	[ThreadStatic]
	private static byte[]? scratchBuffer;

	[ThreadStatic]
	internal static bool scratchBufferUsed;

	private byte[]? buffer = null;

	private int index = 0;

	private bool disposeImmediately = false;

	private static object CreateFormatter(Type type)
	{
		return null;
	}

	static Utf8ValueStringBuilder()
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public Utf8ValueStringBuilder(bool disposeImmediately)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void Dispose()
	{
	}

	public void Grow(int sizeHint)
	{
	}

	public override string ToString()
	{
		return null;
	}

	public Span<byte> GetSpan(int sizeHint)
	{
		return default;
	}

	public void Advance(int count)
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
