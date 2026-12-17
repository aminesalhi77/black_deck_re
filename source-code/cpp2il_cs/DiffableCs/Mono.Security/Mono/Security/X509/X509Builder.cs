namespace Mono.Security.X509;

public abstract class X509Builder
{
	private const string defaultHash = "SHA1"; //Field offset: 0x0
	private string hashName; //Field offset: 0x10

	public string Hash
	{
		 get { } //Length: 8
		 set { } //Length: 100
	}

	protected X509Builder() { }

	private Byte[] Build(ASN1 tbs, string hashoid, Byte[] signature) { }

	public string get_Hash() { }

	protected string GetOid(string hashName) { }

	public void set_Hash(string value) { }

	public override Byte[] Sign(AsymmetricAlgorithm aa) { }

	public override Byte[] Sign(RSA key) { }

	public override Byte[] Sign(DSA key) { }

	protected abstract ASN1 ToBeSigned(string hashName) { }

}

