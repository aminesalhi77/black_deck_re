namespace System.Net;

internal class CredentialKey
{
	internal Uri UriPrefix;

	internal int UriPrefixLength;

	internal string AuthenticationType;

	private int m_HashCode;

	private bool m_ComputedHashCode;

	internal CredentialKey(Uri uriPrefix, string authenticationType)
	{
	}

	internal bool Match(Uri uri, string authenticationType)
	{
		return false;
	}

	internal bool IsPrefix(Uri uri, Uri prefixUri)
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
