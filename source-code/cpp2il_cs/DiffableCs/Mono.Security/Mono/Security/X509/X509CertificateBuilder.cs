namespace Mono.Security.X509;

public class X509CertificateBuilder : X509Builder
{
	private byte version; //Field offset: 0x18
	private Byte[] sn; //Field offset: 0x20
	private string issuer; //Field offset: 0x28
	private DateTime notBefore; //Field offset: 0x30
	private DateTime notAfter; //Field offset: 0x38
	private string subject; //Field offset: 0x40
	private AsymmetricAlgorithm aa; //Field offset: 0x48
	private Byte[] issuerUniqueID; //Field offset: 0x50
	private Byte[] subjectUniqueID; //Field offset: 0x58
	private X509ExtensionCollection extensions; //Field offset: 0x60

	public X509ExtensionCollection Extensions
	{
		 get { } //Length: 8
	}

	public string IssuerName
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Byte[] IssuerUniqueId
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public DateTime NotAfter
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public DateTime NotBefore
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Byte[] SerialNumber
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string SubjectName
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public AsymmetricAlgorithm SubjectPublicKey
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Byte[] SubjectUniqueId
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public byte Version
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public X509CertificateBuilder() { }

	public X509CertificateBuilder(byte version) { }

	public X509ExtensionCollection get_Extensions() { }

	public string get_IssuerName() { }

	public Byte[] get_IssuerUniqueId() { }

	public DateTime get_NotAfter() { }

	public DateTime get_NotBefore() { }

	public Byte[] get_SerialNumber() { }

	public string get_SubjectName() { }

	public AsymmetricAlgorithm get_SubjectPublicKey() { }

	public Byte[] get_SubjectUniqueId() { }

	public byte get_Version() { }

	public void set_IssuerName(string value) { }

	public void set_IssuerUniqueId(Byte[] value) { }

	public void set_NotAfter(DateTime value) { }

	public void set_NotBefore(DateTime value) { }

	public void set_SerialNumber(Byte[] value) { }

	public void set_SubjectName(string value) { }

	public void set_SubjectPublicKey(AsymmetricAlgorithm value) { }

	public void set_SubjectUniqueId(Byte[] value) { }

	public void set_Version(byte value) { }

	private ASN1 SubjectPublicKeyInfo() { }

	protected virtual ASN1 ToBeSigned(string oid) { }

	private Byte[] UniqueIdentifier(Byte[] id) { }

}

