using System.Collections;

namespace System.Net;

public class CredentialCache : ICredentials, ICredentialsByHost, IEnumerable
{
	private class CredentialEnumerator : IEnumerator
	{
		private CredentialCache m_cache;

		private ICredentials[] m_array;

		private int m_index;

		private int m_version;

		object IEnumerator.Current => null;

		internal CredentialEnumerator(CredentialCache cache, Hashtable table, Hashtable hostTable, int version)
		{
		}

		bool IEnumerator.MoveNext()
		{
			return false;
		}

		void IEnumerator.Reset()
		{
		}
	}

	private Hashtable cache;

	private Hashtable cacheForHosts;

	internal int m_version;

	private int m_NumbDefaultCredInCache;

	internal bool IsDefaultInCache => false;

	public static ICredentials DefaultCredentials => null;

	public static NetworkCredential DefaultNetworkCredentials => null;

	public void Add(Uri uriPrefix, string authType, NetworkCredential cred)
	{
	}

	public void Add(string host, int port, string authenticationType, NetworkCredential credential)
	{
	}

	public void Remove(Uri uriPrefix, string authType)
	{
	}

	public void Remove(string host, int port, string authenticationType)
	{
	}

	public NetworkCredential GetCredential(Uri uriPrefix, string authType)
	{
		return null;
	}

	public NetworkCredential GetCredential(string host, int port, string authenticationType)
	{
		return null;
	}

	public IEnumerator GetEnumerator()
	{
		return null;
	}
}
