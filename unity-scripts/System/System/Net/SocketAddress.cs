using System.Net.Sockets;

namespace System.Net;

public class SocketAddress
{
	internal const int IPv6AddressSize = 28;

	internal const int IPv4AddressSize = 16;

	internal int m_Size;

	internal byte[] m_Buffer;

	private const int WriteableOffset = 2;

	private const int MaxSize = 32;

	private bool m_changed;

	private int m_hash;

	public AddressFamily Family => AddressFamily.Unspecified;

	public int Size => 0;

	public byte this[int offset]
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public SocketAddress(AddressFamily family)
	{
	}

	public SocketAddress(AddressFamily family, int size)
	{
	}

	internal SocketAddress(IPAddress ipAddress)
	{
	}

	internal SocketAddress(IPAddress ipaddress, int port)
	{
	}

	internal IPAddress GetIPAddress()
	{
		return null;
	}

	internal IPEndPoint GetIPEndPoint()
	{
		return null;
	}

	internal void CopyAddressSizeIntoBuffer()
	{
	}

	internal int GetAddressSizeOffset()
	{
		return 0;
	}

	internal void SetSize(IntPtr ptr)
	{
	}

	public override bool Equals(object comparand)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public override string ToString()
	{
		return null;
	}
}
