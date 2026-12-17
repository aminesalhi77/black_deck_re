using System;
using System.Security.Cryptography;

namespace Mono.Security.X509;

public class X509CertificateBuilder : X509Builder
{
	private byte version;

	private byte[] sn;

	private string issuer;

	private DateTime notBefore;

	private DateTime notAfter;

	private string subject;

	private AsymmetricAlgorithm aa;

	private byte[] issuerUniqueID;

	private byte[] subjectUniqueID;

	private X509ExtensionCollection extensions;

	public byte Version
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public byte[] SerialNumber
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public string IssuerName
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public DateTime NotBefore
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public DateTime NotAfter
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public string SubjectName
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public AsymmetricAlgorithm SubjectPublicKey
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public byte[] IssuerUniqueId
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public byte[] SubjectUniqueId
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public X509ExtensionCollection Extensions => null;

	public X509CertificateBuilder()
	{
	}

	public X509CertificateBuilder(byte version)
	{
	}

	private ASN1 SubjectPublicKeyInfo()
	{
		return null;
	}

	private byte[] UniqueIdentifier(byte[] id)
	{
		return null;
	}

	protected override ASN1 ToBeSigned(string oid)
	{
		return null;
	}
}
