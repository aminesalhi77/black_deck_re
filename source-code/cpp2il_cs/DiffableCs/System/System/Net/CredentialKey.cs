namespace System.Net;

internal class CredentialKey
{
	internal Uri UriPrefix; //Field offset: 0x10
	internal int UriPrefixLength; //Field offset: 0x18
	internal string AuthenticationType; //Field offset: 0x20
	private int m_HashCode; //Field offset: 0x28
	private bool m_ComputedHashCode; //Field offset: 0x2C

	internal CredentialKey(Uri uriPrefix, string authenticationType) { }

	public virtual bool Equals(object comparand) { }

	public virtual int GetHashCode() { }

	internal bool IsPrefix(Uri uri, Uri prefixUri) { }

	internal bool Match(Uri uri, string authenticationType) { }

	public virtual string ToString() { }

}

