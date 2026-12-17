namespace System.Net;

[Serializable]
public class EndpointPermission
{
	private static char[] dot_char;

	private string hostname;

	private int port;

	private TransportType transport;

	private bool resolved;

	private bool hasWildcard;

	private IPAddress[] addresses;

	public string Hostname => null;

	public int Port => 0;

	public TransportType Transport => (TransportType)0;

	internal EndpointPermission(string hostname, int port, TransportType transport)
	{
	}

	public override bool Equals(object obj)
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

	internal bool IsSubsetOf(EndpointPermission perm)
	{
		return false;
	}

	private bool IsSubsetOf(string addr1, string addr2)
	{
		return false;
	}

	internal EndpointPermission Intersect(EndpointPermission perm)
	{
		return null;
	}

	private string IntersectHostname(EndpointPermission perm)
	{
		return null;
	}

	private string Intersect(string addr1, string addr2)
	{
		return null;
	}

	private int ToNumber(string value)
	{
		return 0;
	}

	internal void Resolve()
	{
	}

	internal void UndoResolve()
	{
	}

	internal EndpointPermission()
	{
	}
}
