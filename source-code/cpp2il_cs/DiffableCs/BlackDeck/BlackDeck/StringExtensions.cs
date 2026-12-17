namespace BlackDeck;

[Extension]
[Nullable(0)]
[NullableContext(1)]
public static class StringExtensions
{

	[Extension]
	public static void CopyBuffer(string input) { }

	[Extension]
	public static string CreateMD5(string input) { }

	[Extension]
	public static BigInteger GetBigIntegerHash(string input) { }

	[Extension]
	public static string ToColor(string value, Color color) { }

	[Extension]
	public static string ToColor(string value, string color) { }

	[Extension]
	public static string ToCyan(string value) { }

	[Extension]
	public static string ToGreen(string value) { }

	[Extension]
	public static string ToRed(string value) { }

	[Extension]
	public static string ToString(int value, ColorType colorType) { }

	[Extension]
	public static string ToYellow(string value) { }

	[Extension]
	public static string Truncate(string value, int maxLength) { }

}

