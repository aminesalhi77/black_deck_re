using System.Runtime.CompilerServices;

namespace System.Numerics;

[System.Runtime.CompilerServices.Intrinsic]
internal struct Vector<T> : IEquatable<Vector<T>>, IFormattable where T : struct
{
	private struct VectorSizeHelper
	{
		internal Vector<T> _placeholder;

		internal byte _byte;
	}

	private System.Numerics.Register register = default;

	private static readonly int s_count;

	private static readonly Vector<T> s_zero;

	private static readonly Vector<T> s_one;

	private static readonly Vector<T> s_allOnes;

	public static int Count
	{
		[System.Runtime.CompilerServices.Intrinsic]
		get
		{
			return 0;
		}
	}

	public static Vector<T> Zero
	{
		[System.Runtime.CompilerServices.Intrinsic]
		get
		{
			return default;
		}
	}

	public T this[int index]
	{
		[System.Runtime.CompilerServices.Intrinsic]
		get
		{
			return default;
		}
	}

	private static int InitializeCount()
	{
		return 0;
	}

	[System.Runtime.CompilerServices.Intrinsic]
	public Vector(T value)
	{
	}

	internal unsafe Vector(void* dataPointer)
	{
	}

	internal unsafe Vector(void* dataPointer, int offset)
	{
	}

	private Vector(ref System.Numerics.Register existingRegister)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public override bool Equals(object obj)
	{
		return false;
	}

	[System.Runtime.CompilerServices.Intrinsic]
	public bool Equals(Vector<T> other)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public override string ToString()
	{
		return null;
	}

	public string ToString(string format, IFormatProvider formatProvider)
	{
		return null;
	}

	[System.Runtime.CompilerServices.Intrinsic]
	public static Vector<T> operator |(Vector<T> left, Vector<T> right)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(Vector<T> left, Vector<T> right)
	{
		return false;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(Vector<T> left, Vector<T> right)
	{
		return false;
	}

	[System.Runtime.CompilerServices.Intrinsic]
	public static explicit operator Vector<byte>(Vector<T> value)
	{
		return default;
	}

	[System.Runtime.CompilerServices.Intrinsic]
	[CLSCompliant(false)]
	public static explicit operator Vector<ulong>(Vector<T> value)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[System.Runtime.CompilerServices.Intrinsic]
	internal static Vector<T> Equals(Vector<T> left, Vector<T> right)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[System.Runtime.CompilerServices.Intrinsic]
	internal static Vector<T> LessThan(Vector<T> left, Vector<T> right)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static bool ScalarEquals(T left, T right)
	{
		return false;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static bool ScalarLessThan(T left, T right)
	{
		return false;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static T GetOneValue()
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static T GetAllBitsSetValue()
	{
		return default;
	}
}
[System.Runtime.CompilerServices.Intrinsic]
internal static class Vector
{
	public static bool IsHardwareAccelerated
	{
		[System.Runtime.CompilerServices.Intrinsic]
		get
		{
			return false;
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Vector<T> Equals<T>(Vector<T> left, Vector<T> right) where T : struct
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Vector<T> LessThan<T>(Vector<T> left, Vector<T> right) where T : struct
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Vector<T> BitwiseOr<T>(Vector<T> left, Vector<T> right) where T : struct
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Vector<byte> AsVectorByte<T>(Vector<T> value) where T : struct
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[CLSCompliant(false)]
	public static Vector<ulong> AsVectorUInt64<T>(Vector<T> value) where T : struct
	{
		return default;
	}
}
