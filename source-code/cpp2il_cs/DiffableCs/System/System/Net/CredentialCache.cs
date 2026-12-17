namespace System.Net;

public class CredentialCache : ICredentials, ICredentialsByHost, IEnumerable
{
	private class CredentialEnumerator : IEnumerator
	{
		private CredentialCache m_cache; //Field offset: 0x10
		private ICredentials[] m_array; //Field offset: 0x18
		private int m_index; //Field offset: 0x20
		private int m_version; //Field offset: 0x24

		private override object System.Collections.IEnumerator.Current
		{
			private get { } //Length: 188
		}

		internal CredentialEnumerator(CredentialCache cache, Hashtable table, Hashtable hostTable, int version) { }

		private override object System.Collections.IEnumerator.get_Current() { }

		private override bool System.Collections.IEnumerator.MoveNext() { }

		private override void System.Collections.IEnumerator.Reset() { }

	}

	private Hashtable cache; //Field offset: 0x10
	private Hashtable cacheForHosts; //Field offset: 0x18
	internal int m_version; //Field offset: 0x20
	private int m_NumbDefaultCredInCache; //Field offset: 0x24

	public static ICredentials DefaultCredentials
	{
		 get { } //Length: 88
	}

	public static NetworkCredential DefaultNetworkCredentials
	{
		 get { } //Length: 88
	}

	internal bool IsDefaultInCache
	{
		internal get { } //Length: 16
	}

	public CredentialCache() { }

	public void Add(Uri uriPrefix, string authType, NetworkCredential cred) { }

	public void Add(string host, int port, string authenticationType, NetworkCredential credential) { }

	public static ICredentials get_DefaultCredentials() { }

	public static NetworkCredential get_DefaultNetworkCredentials() { }

	internal bool get_IsDefaultInCache() { }

	public override NetworkCredential GetCredential(Uri uriPrefix, string authType) { }

	public override NetworkCredential GetCredential(string host, int port, string authenticationType) { }

	public override IEnumerator GetEnumerator() { }

	public void Remove(Uri uriPrefix, string authType) { }

	public void Remove(string host, int port, string authenticationType) { }

}

