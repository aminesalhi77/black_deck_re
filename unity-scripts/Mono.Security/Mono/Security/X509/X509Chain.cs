namespace Mono.Security.X509;

public class X509Chain
{
	private X509CertificateCollection roots;

	private X509CertificateCollection certs;

	private X509Certificate _root;

	private X509CertificateCollection _chain;

	private X509ChainStatusFlags _status;

	public X509CertificateCollection Chain => null;

	public X509Certificate Root => null;

	public X509ChainStatusFlags Status => X509ChainStatusFlags.NoError;

	public X509CertificateCollection TrustAnchors
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public X509Chain()
	{
	}

	public X509Chain(X509CertificateCollection chain)
	{
	}

	public void LoadCertificate(X509Certificate x509)
	{
	}

	public void LoadCertificates(X509CertificateCollection collection)
	{
	}

	public X509Certificate FindByIssuerName(string issuerName)
	{
		return null;
	}

	public bool Build(X509Certificate leaf)
	{
		return false;
	}

	public void Reset()
	{
	}

	private bool IsValid(X509Certificate cert)
	{
		return false;
	}

	private X509Certificate FindCertificateParent(X509Certificate child)
	{
		return null;
	}

	private X509Certificate FindCertificateRoot(X509Certificate potentialRoot)
	{
		return null;
	}

	private bool IsTrusted(X509Certificate potentialTrusted)
	{
		return false;
	}

	private bool IsParent(X509Certificate child, X509Certificate parent)
	{
		return false;
	}
}
