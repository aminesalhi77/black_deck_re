using System;
using System.Runtime.CompilerServices;

namespace Cysharp.Net.Http;

internal static class UnsafeUtilities
{
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static string GetStringFromUtf8Bytes(ReadOnlySpan<byte> bytes)
	{
		return null;
	}

	public static bool EqualsIgnoreCase(ReadOnlySpan<byte> left, ReadOnlySpan<byte> right)
	{
		return false;
	}

	public static bool EqualsIgnoreCase(ref byte left, ref byte right, uint length)
	{
		return false;
	}
}
