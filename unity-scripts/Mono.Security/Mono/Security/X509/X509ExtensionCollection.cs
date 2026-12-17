using System.Collections;

namespace Mono.Security.X509;

public sealed class X509ExtensionCollection : CollectionBase, IEnumerable
{
	private bool readOnly;

	public X509Extension this[int index] => null;

	public X509Extension this[string oid] => null;

	public X509ExtensionCollection()
	{
	}

	public X509ExtensionCollection(ASN1 asn1)
	{
	}

	public int Add(X509Extension extension)
	{
		return 0;
	}

	public void AddRange(X509Extension[] extension)
	{
	}

	public void AddRange(X509ExtensionCollection collection)
	{
	}

	public bool Contains(X509Extension extension)
	{
		return false;
	}

	public bool Contains(string oid)
	{
		return false;
	}

	public void CopyTo(X509Extension[] extensions, int index)
	{
	}

	public int IndexOf(X509Extension extension)
	{
		return 0;
	}

	public int IndexOf(string oid)
	{
		return 0;
	}

	public void Insert(int index, X509Extension extension)
	{
	}

	public void Remove(X509Extension extension)
	{
	}

	public void Remove(string oid)
	{
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}

	public byte[] GetBytes()
	{
		return null;
	}
}
