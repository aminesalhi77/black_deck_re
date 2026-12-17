namespace BlackDeck;

[Extension]
[Nullable(0)]
[NullableContext(1)]
public static class CryptoExtensions
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<Byte, IEnumerable`1<Char>> <>9__2_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<Char, String> <>9__2_1; //Field offset: 0x10
		[Nullable(0)]
		public static Func<Byte, IEnumerable`1<Char>> <>9__3_0; //Field offset: 0x18
		[Nullable(0)]
		public static Func<Char, String> <>9__3_1; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal IEnumerable<Char> <Md5HashHex>b__2_0(byte b) { }

		[NullableContext(0)]
		internal string <Md5HashHex>b__2_1(char c) { }

		[NullableContext(0)]
		internal IEnumerable<Char> <SHA1HashHex>b__3_0(byte b) { }

		[NullableContext(0)]
		internal string <SHA1HashHex>b__3_1(char c) { }

	}

	private static readonly SHA1 Sha1; //Field offset: 0x0
	private static readonly MD5 Md5; //Field offset: 0x8

	private static CryptoExtensions() { }

	[Extension]
	public static string DeEncrypt(string hash, string key) { }

	[Extension]
	public static string Md5HashHex(string str) { }

	[Extension]
	public static string SHA1HashHex(string str) { }

}

