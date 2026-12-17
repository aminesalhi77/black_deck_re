namespace Mono.Security.X509;

[DefaultMember("Item")]
public sealed class X509ExtensionCollection : CollectionBase, IEnumerable
{
	private bool readOnly; //Field offset: 0x18

	public X509Extension Item
	{
		 get { } //Length: 152
	}

	public X509Extension Item
	{
		 get { } //Length: 176
	}

	public X509ExtensionCollection() { }

	public X509ExtensionCollection(ASN1 asn1) { }

	public int Add(X509Extension extension) { }

	public void AddRange(X509Extension[] extension) { }

	public void AddRange(X509ExtensionCollection collection) { }

	public bool Contains(X509Extension extension) { }

	public bool Contains(string oid) { }

	public void CopyTo(X509Extension[] extensions, int index) { }

	public X509Extension get_Item(string oid) { }

	public X509Extension get_Item(int index) { }

	public Byte[] GetBytes() { }

	public int IndexOf(string oid) { }

	public int IndexOf(X509Extension extension) { }

	public void Insert(int index, X509Extension extension) { }

	public void Remove(X509Extension extension) { }

	public void Remove(string oid) { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

