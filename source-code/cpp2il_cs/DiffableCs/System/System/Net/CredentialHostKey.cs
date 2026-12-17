namespace System.Net;

internal class CredentialHostKey
{
	internal string Host; //Field offset: 0x10
	internal string AuthenticationType; //Field offset: 0x18
	internal int Port; //Field offset: 0x20
	private int m_HashCode; //Field offset: 0x24
	private bool m_ComputedHashCode; //Field offset: 0x28

	internal CredentialHostKey(string host, int port, string authenticationType) { }

	public virtual bool Equals(object comparand) { }

	public virtual int GetHashCode() { }

	internal bool Match(string host, int port, string authenticationType) { }

	public virtual string ToString() { }

}

