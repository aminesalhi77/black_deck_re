namespace UnityEngine.UI.Extensions;

[Nullable(0)]
[NullableContext(1)]
public static class CLZF2
{
	private static readonly uint HLOG; //Field offset: 0x0
	private static readonly uint HSIZE; //Field offset: 0x4
	private static readonly uint MAX_LIT; //Field offset: 0x8
	private static readonly uint MAX_OFF; //Field offset: 0xC
	private static readonly uint MAX_REF; //Field offset: 0x10
	private static readonly Int64[] HashTable; //Field offset: 0x18

	private static CLZF2() { }

	public static Byte[] Compress(Byte[] inputBytes) { }

	public static Byte[] Decompress(Byte[] inputBytes) { }

	public static int lzf_compress(Byte[] input, ref Byte[] output) { }

	public static int lzf_decompress(Byte[] input, ref Byte[] output) { }

}

