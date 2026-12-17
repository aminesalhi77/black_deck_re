namespace System;

internal static class HexConverter
{
	internal enum Casing
	{
		Upper = 0,
		Lower = 8224,
	}


	public static void ToBytesBuffer(byte value, Span<Byte> buffer, int startingIndex = 0, Casing casing = 0) { }

	public static void ToCharsBuffer(byte value, Span<Char> buffer, int startingIndex = 0, Casing casing = 0) { }

}

