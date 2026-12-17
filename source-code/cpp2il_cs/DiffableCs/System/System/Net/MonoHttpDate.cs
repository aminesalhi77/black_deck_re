namespace System.Net;

internal class MonoHttpDate
{
	private static readonly string rfc1123_date; //Field offset: 0x0
	private static readonly string rfc850_date; //Field offset: 0x8
	private static readonly string asctime_date; //Field offset: 0x10
	private static readonly String[] formats; //Field offset: 0x18

	private static MonoHttpDate() { }

	public MonoHttpDate() { }

	internal static DateTime Parse(string dateStr) { }

}

