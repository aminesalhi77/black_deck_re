using System.Collections;

namespace Mono.Security.X509;

public class X509Store
{
	private string _storePath;

	private X509CertificateCollection _certificates;

	private ArrayList _crls;

	private bool _crl;

	private bool _newFormat;

	private string _name;

	public X509CertificateCollection Certificates => null;

	public ArrayList Crls => null;

	public string Name => null;

	internal X509Store(string path, bool crl, bool newFormat)
	{
	}

	public void Clear()
	{
	}

	private void ClearCertificates()
	{
	}

	private void ClearCrls()
	{
	}

	public void Import(X509Certificate certificate)
	{
	}

	public void Import(X509Crl crl)
	{
	}

	public void Remove(X509Certificate certificate)
	{
	}

	public void Remove(X509Crl crl)
	{
	}

	private void ImportNewFormat(X509Certificate certificate)
	{
	}

	private void RemoveNewFormat(X509Certificate certificate)
	{
	}

	private string GetUniqueNameWithSerial(X509Certificate certificate)
	{
		return null;
	}

	private string GetUniqueName(X509Certificate certificate, byte[] serial = null)
	{
		return null;
	}

	private string GetUniqueName(X509Crl crl)
	{
		return null;
	}

	private byte[] GetUniqueName(X509ExtensionCollection extensions, byte[] serial = null)
	{
		return null;
	}

	private string GetUniqueName(string method, byte[] name, string fileExtension)
	{
		return null;
	}

	private byte[] Load(string filename)
	{
		return null;
	}

	private X509Certificate LoadCertificate(string filename)
	{
		return null;
	}

	private X509Crl LoadCrl(string filename)
	{
		return null;
	}

	private bool CheckStore(string path, bool throwException)
	{
		return false;
	}

	private X509CertificateCollection BuildCertificatesCollection(string storeName)
	{
		return null;
	}

	private ArrayList BuildCrlsCollection(string storeName)
	{
		return null;
	}
}
