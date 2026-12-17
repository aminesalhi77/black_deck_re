using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace System;

internal static class SpanHelpers
{
	[StructLayout((LayoutKind)0, Size = 64)]
	private struct Reg64
	{
	}

	[StructLayout((LayoutKind)0, Size = 32)]
	private struct Reg32
	{
	}

	[StructLayout((LayoutKind)0, Size = 16)]
	private struct Reg16
	{
	}

	public static class PerTypeValues<T>
	{
		public static readonly bool IsReferenceOrContainsReferences;

		public static readonly T[] EmptyArray;

		public static readonly IntPtr ArrayAdjustment;

		private static IntPtr MeasureArrayAdjustment()
		{
			return (IntPtr)0;
		}
	}

	public static int IndexOf(ref byte searchSpace, byte value, int length)
	{
		return 0;
	}

	public static int IndexOfAny(ref byte searchSpace, byte value0, byte value1, byte value2, int length)
	{
		return 0;
	}

	public static bool SequenceEqual(ref byte first, ref byte second, NUInt length)
	{
		return false;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static int LocateFirstFoundByte(Vector<byte> match)
	{
		return 0;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static int LocateFirstFoundByte(ulong match)
	{
		return 0;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static Vector<byte> GetVector(byte vectorByte)
	{
		return default;
	}

	public static int IndexOf(ref char searchSpace, char value, int length)
	{
		return 0;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static int LocateFirstFoundChar(Vector<ushort> match)
	{
		return 0;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static int LocateFirstFoundChar(ulong match)
	{
		return 0;
	}

	public static int IndexOf<T>(ref T searchSpace, T value, int length) where T : IEquatable<T>
	{
		return 0;
	}

	public static int IndexOfAny<T>(ref T searchSpace, T value0, T value1, T value2, int length) where T : IEquatable<T>
	{
		return 0;
	}

	public static bool SequenceEqual<T>(ref T first, ref T second, int length) where T : IEquatable<T>
	{
		return false;
	}

	public static void CopyTo<T>(ref T dst, int dstLength, ref T src, int srcLength)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static IntPtr Add<T>(this IntPtr start, int index)
	{
		return (IntPtr)0;
	}

	public static bool IsReferenceOrContainsReferences<T>()
	{
		return false;
	}

	private static bool IsReferenceOrContainsReferencesCore(Type type)
	{
		return false;
	}

	public unsafe static void ClearLessThanPointerSized(byte* ptr, UIntPtr byteLength)
	{
	}

	public static void ClearLessThanPointerSized(ref byte b, UIntPtr byteLength)
	{
	}

	public static void ClearPointerSizedWithoutReferences(ref byte b, UIntPtr byteLength)
	{
	}

	public static void ClearPointerSizedWithReferences(ref IntPtr ip, UIntPtr pointerSizeLength)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static bool LessThanEqual(this IntPtr index, UIntPtr length)
	{
		return false;
	}
}
