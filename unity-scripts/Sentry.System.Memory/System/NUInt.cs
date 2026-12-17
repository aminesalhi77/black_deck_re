using System.Runtime.CompilerServices;

namespace System;

internal struct NUInt
{
	private unsafe readonly void* _value = null;

	private unsafe NUInt(uint value)
	{
	}

	private unsafe NUInt(ulong value)
	{
	}

	public static explicit operator NUInt(int value)
	{
		return default;
	}

	public unsafe static explicit operator void*(NUInt value)
	{
		return null;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static NUInt operator *(NUInt left, NUInt right)
	{
		return default;
	}
}
