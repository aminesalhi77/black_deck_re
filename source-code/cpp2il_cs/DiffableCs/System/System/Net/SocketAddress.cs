namespace System.Net;

[DefaultMember("Item")]
public class SocketAddress
{
	internal const int IPv6AddressSize = 28; //Field offset: 0x0
	internal const int IPv4AddressSize = 16; //Field offset: 0x0
	private const int WriteableOffset = 2; //Field offset: 0x0
	private const int MaxSize = 32; //Field offset: 0x0
	internal int m_Size; //Field offset: 0x10
	internal Byte[] m_Buffer; //Field offset: 0x18
	private bool m_changed; //Field offset: 0x20
	private int m_hash; //Field offset: 0x24

	public AddressFamily Family
	{
		 get { } //Length: 48
	}

	public byte Item
	{
		 get { } //Length: 116
		 set { } //Length: 136
	}

	public int Size
	{
		 get { } //Length: 8
	}

	public SocketAddress(AddressFamily family) { }

	public SocketAddress(AddressFamily family, int size) { }

	internal SocketAddress(IPAddress ipAddress) { }

	internal SocketAddress(IPAddress ipaddress, int port) { }

	internal void CopyAddressSizeIntoBuffer() { }

	public virtual bool Equals(object comparand) { }

	public AddressFamily get_Family() { }

	public byte get_Item(int offset) { }

	public int get_Size() { }

	internal int GetAddressSizeOffset() { }

	public virtual int GetHashCode() { }

	internal IPAddress GetIPAddress() { }

	internal IPEndPoint GetIPEndPoint() { }

	public void set_Item(int offset, byte value) { }

	internal void SetSize(IntPtr ptr) { }

	public virtual string ToString() { }

}

