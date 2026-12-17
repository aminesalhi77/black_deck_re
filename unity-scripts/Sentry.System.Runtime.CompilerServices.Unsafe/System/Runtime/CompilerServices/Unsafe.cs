using System.Runtime.Versioning;

namespace System.Runtime.CompilerServices;

internal static class Unsafe
{
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[System.Runtime.Versioning.NonVersionable]
	public unsafe static T Read<T>(void* source)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[System.Runtime.Versioning.NonVersionable]
	public static T ReadUnaligned<T>(ref byte source)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[System.Runtime.Versioning.NonVersionable]
	public static void WriteUnaligned<T>(ref byte destination, T value)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[System.Runtime.Versioning.NonVersionable]
	public unsafe static void* AsPointer<T>(ref T value)
	{
		return null;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[System.Runtime.Versioning.NonVersionable]
	public static int SizeOf<T>()
	{
		return 0;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[System.Runtime.Versioning.NonVersionable]
	public static void CopyBlock(ref byte destination, ref byte source, uint byteCount)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[System.Runtime.Versioning.NonVersionable]
	public unsafe static void InitBlockUnaligned(void* startAddress, byte value, uint byteCount)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[System.Runtime.Versioning.NonVersionable]
	public static void InitBlockUnaligned(ref byte startAddress, byte value, uint byteCount)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[System.Runtime.Versioning.NonVersionable]
	public static T As<T>(object o) where T : class
	{
		return null;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[System.Runtime.Versioning.NonVersionable]
	public unsafe static ref T AsRef<T>(void* source)
	{
		throw null;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[System.Runtime.Versioning.NonVersionable]
	public static ref TTo As<TFrom, TTo>(ref TFrom source)
	{
		throw null;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[System.Runtime.Versioning.NonVersionable]
	public static ref T Add<T>(ref T source, int elementOffset)
	{
		throw null;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[System.Runtime.Versioning.NonVersionable]
	public static ref T Add<T>(ref T source, IntPtr elementOffset)
	{
		throw null;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[System.Runtime.Versioning.NonVersionable]
	public static ref T AddByteOffset<T>(ref T source, IntPtr byteOffset)
	{
		throw null;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[System.Runtime.Versioning.NonVersionable]
	public static IntPtr ByteOffset<T>(ref T origin, ref T target)
	{
		return (IntPtr)0;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[System.Runtime.Versioning.NonVersionable]
	public static bool AreSame<T>(ref T left, ref T right)
	{
		return false;
	}
}
