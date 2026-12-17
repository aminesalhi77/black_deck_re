namespace System.Net;

internal sealed class ListenerPrefix
{
	private string original;

	private string host;

	private ushort port;

	private string path;

	private bool secure;

	private IPAddress[] addresses;

	public HttpListener Listener;

	public IPAddress[] Addresses
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public bool Secure => false;

	public string Host => null;

	public int Port => 0;

	public string Path => null;

	public ListenerPrefix(string prefix)
	{
	}

	public override string ToString()
	{
		return null;
	}

	public override bool Equals(object o)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	private void Parse(string uri)
	{
	}

	public static void CheckUri(string uri)
	{
	}
}
