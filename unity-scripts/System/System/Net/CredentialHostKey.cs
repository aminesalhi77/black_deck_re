namespace System.Net;

internal class CredentialHostKey
{
	internal string Host;

	internal string AuthenticationType;

	internal int Port;

	private int m_HashCode;

	private bool m_ComputedHashCode;

	internal CredentialHostKey(string host, int port, string authenticationType)
	{
	}

	internal bool Match(string host, int port, string authenticationType)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public override bool Equals(object comparand)
	{
		return false;
	}

	public override string ToString()
	{
		return null;
	}
}
