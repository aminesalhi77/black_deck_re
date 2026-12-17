namespace System.Net;

public class IPEndPoint : EndPoint
{
	public const int MinPort = 0; //Field offset: 0x0
	public const int MaxPort = 65535; //Field offset: 0x0
	internal const int AnyPort = 0; //Field offset: 0x0
	internal static IPEndPoint Any; //Field offset: 0x0
	internal static IPEndPoint IPv6Any; //Field offset: 0x8
	private IPAddress _address; //Field offset: 0x10
	private int _port; //Field offset: 0x18

	public IPAddress Address
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public virtual AddressFamily AddressFamily
	{
		 get { } //Length: 44
	}

	public int Port
	{
		 get { } //Length: 8
		 set { } //Length: 120
	}

	private static IPEndPoint() { }

	public IPEndPoint(long address, int port) { }

	public IPEndPoint(IPAddress address, int port) { }

	public virtual EndPoint Create(SocketAddress socketAddress) { }

	public virtual bool Equals(object comparand) { }

	public IPAddress get_Address() { }

	public virtual AddressFamily get_AddressFamily() { }

	public int get_Port() { }

	public virtual int GetHashCode() { }

	public virtual SocketAddress Serialize() { }

	public void set_Address(IPAddress value) { }

	public void set_Port(int value) { }

	public virtual string ToString() { }

}

