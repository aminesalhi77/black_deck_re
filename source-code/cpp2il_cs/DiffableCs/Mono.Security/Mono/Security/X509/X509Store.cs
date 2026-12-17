namespace Mono.Security.X509;

public class X509Store
{
	private string _storePath; //Field offset: 0x10
	private X509CertificateCollection _certificates; //Field offset: 0x18
	private ArrayList _crls; //Field offset: 0x20
	private bool _crl; //Field offset: 0x28
	private bool _newFormat; //Field offset: 0x29
	private string _name; //Field offset: 0x30

	public X509CertificateCollection Certificates
	{
		 get { } //Length: 68
	}

	public ArrayList Crls
	{
		 get { } //Length: 152
	}

	public string Name
	{
		 get { } //Length: 180
	}

	internal X509Store(string path, bool crl, bool newFormat) { }

	private X509CertificateCollection BuildCertificatesCollection(string storeName) { }

	private ArrayList BuildCrlsCollection(string storeName) { }

	private bool CheckStore(string path, bool throwException) { }

	public void Clear() { }

	private void ClearCertificates() { }

	private void ClearCrls() { }

	public X509CertificateCollection get_Certificates() { }

	public ArrayList get_Crls() { }

	public string get_Name() { }

	private string GetUniqueName(string method, Byte[] name, string fileExtension) { }

	private Byte[] GetUniqueName(X509ExtensionCollection extensions, Byte[] serial = null) { }

	private string GetUniqueName(X509Crl crl) { }

	private string GetUniqueName(X509Certificate certificate, Byte[] serial = null) { }

	private string GetUniqueNameWithSerial(X509Certificate certificate) { }

	public void Import(X509Crl crl) { }

	public void Import(X509Certificate certificate) { }

	private void ImportNewFormat(X509Certificate certificate) { }

	private Byte[] Load(string filename) { }

	private X509Certificate LoadCertificate(string filename) { }

	private X509Crl LoadCrl(string filename) { }

	public void Remove(X509Crl crl) { }

	public void Remove(X509Certificate certificate) { }

	private void RemoveNewFormat(X509Certificate certificate) { }

}

