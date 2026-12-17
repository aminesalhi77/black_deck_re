using System.Security.Cryptography;

namespace Mono.Security.X509;

public abstract class X509Builder
{
	private const string defaultHash = "SHA1";

	private string hashName;

	public string Hash
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	protected abstract ASN1 ToBeSigned(string hashName);

	protected string GetOid(string hashName)
	{
		return null;
	}

	public virtual byte[] Sign(AsymmetricAlgorithm aa)
	{
		return null;
	}

	private byte[] Build(ASN1 tbs, string hashoid, byte[] signature)
	{
		return null;
	}

	public virtual byte[] Sign(RSA key)
	{
		return null;
	}

	public virtual byte[] Sign(DSA key)
	{
		return null;
	}
}
