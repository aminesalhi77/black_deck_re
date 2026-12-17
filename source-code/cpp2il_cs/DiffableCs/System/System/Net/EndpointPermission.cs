namespace System.Net;

public class EndpointPermission
{
	private static Char[] dot_char; //Field offset: 0x0
	private string hostname; //Field offset: 0x10
	private int port; //Field offset: 0x18
	private TransportType transport; //Field offset: 0x1C
	private bool resolved; //Field offset: 0x20
	private bool hasWildcard; //Field offset: 0x21
	private IPAddress[] addresses; //Field offset: 0x28

	public string Hostname
	{
		 get { } //Length: 8
	}

	public int Port
	{
		 get { } //Length: 8
	}

	public TransportType Transport
	{
		 get { } //Length: 8
	}

	private static EndpointPermission() { }

	internal EndpointPermission(string hostname, int port, TransportType transport) { }

	internal EndpointPermission() { }

	public virtual bool Equals(object obj) { }

	public string get_Hostname() { }

	public int get_Port() { }

	public TransportType get_Transport() { }

	public virtual int GetHashCode() { }

	internal EndpointPermission Intersect(EndpointPermission perm) { }

	private string Intersect(string addr1, string addr2) { }

	private string IntersectHostname(EndpointPermission perm) { }

	internal bool IsSubsetOf(EndpointPermission perm) { }

	private bool IsSubsetOf(string addr1, string addr2) { }

	internal void Resolve() { }

	private int ToNumber(string value) { }

	public virtual string ToString() { }

	internal void UndoResolve() { }

}

