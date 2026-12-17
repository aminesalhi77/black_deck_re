namespace Ionic.Crc;

[ClassInterface(ClassInterfaceType::AutoDispatch (1))]
[ComVisible(True)]
[Guid("ebc25cf6-9120-4283-b972-0e5520d0000C")]
[Nullable(0)]
[NullableContext(1)]
public class CRC32
{
	private uint dwPolynomial; //Field offset: 0x10
	private long _TotalBytesRead; //Field offset: 0x18
	private bool reverseBits; //Field offset: 0x20
	private UInt32[] crc32Table; //Field offset: 0x28
	private uint _register; //Field offset: 0x30

	public int Crc32Result
	{
		 get { } //Length: 12
	}

	public long TotalBytesRead
	{
		 get { } //Length: 8
	}

	public CRC32() { }

	public CRC32(bool reverseBits) { }

	public CRC32(int polynomial, bool reverseBits) { }

	private void GenerateLookupTable() { }

	public int get_Crc32Result() { }

	public long get_TotalBytesRead() { }

	private static uint ReverseBits(uint data) { }

	private static byte ReverseBits(byte data) { }

	public void SlurpBlock(Byte[] block, int offset, int count) { }

}

