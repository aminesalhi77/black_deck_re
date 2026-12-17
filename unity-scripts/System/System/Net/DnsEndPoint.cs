using System.Net.Sockets;

namespace System.Net;

public class DnsEndPoint : EndPoint
{
	private string m_Host;

	private int m_Port;

	private AddressFamily m_Family;

	public string Host => null;

	public override AddressFamily AddressFamily => AddressFamily.Unspecified;

	public int Port => 0;

	public DnsEndPoint(string host, int port)
	{
	}

	public DnsEndPoint(string host, int port, AddressFamily addressFamily)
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
