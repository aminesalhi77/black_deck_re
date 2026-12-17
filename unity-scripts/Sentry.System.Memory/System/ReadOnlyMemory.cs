using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace System;

[DebuggerDisplay("{ToString(),raw}")]
[DebuggerTypeProxy(typeof(System.MemoryDebugView<>))]
internal readonly struct ReadOnlyMemory<T>
{
	private readonly object _object = null;

	private readonly int _index = 0;

	private readonly int _length = 0;

	public static ReadOnlyMemory<T> Empty => default;

	public int Length => 0;

	public bool IsEmpty => false;

	public ReadOnlySpan<T> Span
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			return default;
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public ReadOnlyMemory(T[] array)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public ReadOnlyMemory(T[] array, int start, int length)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal ReadOnlyMemory(object obj, int start, int length)
	{
	}

	public static implicit operator ReadOnlyMemory<T>(T[] array)
	{
		return default;
	}

	public override string ToString()
	{
		return null;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public ReadOnlyMemory<T> Slice(int start)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public ReadOnlyMemory<T> Slice(int start, int length)
	{
		return default;
	}

	public T[] ToArray()
	{
		return null;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override bool Equals(object obj)
	{
		return false;
	}

	public bool Equals(ReadOnlyMemory<T> other)
	{
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override int GetHashCode()
	{
		return 0;
	}

	private static int CombineHashCodes(int left, int right)
	{
		return 0;
	}

	private static int CombineHashCodes(int h1, int h2, int h3)
	{
		return 0;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal object GetObjectStartLength(out int start, out int length)
	{
		start = default;
		length = default;
		return null;
	}
}
