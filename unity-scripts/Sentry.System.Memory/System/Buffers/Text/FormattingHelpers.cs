using System.Runtime.CompilerServices;

namespace System.Buffers.Text;

internal static class FormattingHelpers
{
	public enum HexCasing : uint
	{
		Uppercase = 0u,
		Lowercase = 8224u
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static char GetSymbolOrDefault(in StandardFormat format, char defaultSymbol)
	{
		return '\0';
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void FillWithAsciiZeros(Span<byte> buffer)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void WriteHexByte(byte value, Span<byte> buffer, int startingIndex = 0, HexCasing casing = HexCasing.Uppercase)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void WriteDigits(ulong value, Span<byte> buffer)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void WriteDigitsWithGroupSeparator(ulong value, Span<byte> buffer)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void WriteDigits(uint value, Span<byte> buffer)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void WriteFourDecimalDigits(uint value, Span<byte> buffer, int startingIndex = 0)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void WriteTwoDecimalDigits(uint value, Span<byte> buffer, int startingIndex = 0)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static ulong DivMod(ulong numerator, ulong denominator, out ulong modulo)
	{
		modulo = default;
		return 0uL;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint DivMod(uint numerator, uint denominator, out uint modulo)
	{
		modulo = default;
		return 0u;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int CountDecimalTrailingZeros(uint value, out uint valueWithoutTrailingZeros)
	{
		valueWithoutTrailingZeros = default;
		return 0;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int CountDigits(ulong value)
	{
		return 0;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int CountDigits(uint value)
	{
		return 0;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int CountHexDigits(ulong value)
	{
		return 0;
	}
}
