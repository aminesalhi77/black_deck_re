namespace Mono.Security.X509;

[DefaultMember("Item")]
public class X509Crl
{
	internal class X509CrlEntry
	{
		private Byte[] sn; //Field offset: 0x10
		private DateTime revocationDate; //Field offset: 0x18
		private X509ExtensionCollection extensions; //Field offset: 0x20

		public X509ExtensionCollection Extensions
		{
			 get { } //Length: 8
		}

		public DateTime RevocationDate
		{
			 get { } //Length: 8
		}

		public Byte[] SerialNumber
		{
			 get { } //Length: 120
		}

		internal X509CrlEntry(Byte[] serialNumber, DateTime revocationDate, X509ExtensionCollection extensions) { }

		internal X509CrlEntry(ASN1 entry) { }

		public X509ExtensionCollection get_Extensions() { }

		public DateTime get_RevocationDate() { }

		public Byte[] get_SerialNumber() { }

		public Byte[] GetBytes() { }

	}

	private string issuer; //Field offset: 0x10
	private byte version; //Field offset: 0x18
	private DateTime thisUpdate; //Field offset: 0x20
	private DateTime nextUpdate; //Field offset: 0x28
	private ArrayList entries; //Field offset: 0x30
	private string signatureOID; //Field offset: 0x38
	private Byte[] signature; //Field offset: 0x40
	private X509ExtensionCollection extensions; //Field offset: 0x48
	private Byte[] encoded; //Field offset: 0x50
	private Byte[] hash_value; //Field offset: 0x58

	public ArrayList Entries
	{
		 get { } //Length: 12
	}

	public X509ExtensionCollection Extensions
	{
		 get { } //Length: 8
	}

	public Byte[] Hash
	{
		 get { } //Length: 552
	}

	public bool IsCurrent
	{
		 get { } //Length: 96
	}

	public string IssuerName
	{
		 get { } //Length: 8
	}

	public X509CrlEntry Item
	{
		 get { } //Length: 152
	}

	public X509CrlEntry Item
	{
		 get { } //Length: 4
	}

	public DateTime NextUpdate
	{
		 get { } //Length: 8
	}

	public Byte[] RawData
	{
		 get { } //Length: 120
	}

	public Byte[] Signature
	{
		 get { } //Length: 116
	}

	public string SignatureAlgorithm
	{
		 get { } //Length: 8
	}

	public DateTime ThisUpdate
	{
		 get { } //Length: 8
	}

	public byte Version
	{
		 get { } //Length: 8
	}

	public X509Crl(Byte[] crl) { }

	private bool Compare(Byte[] array1, Byte[] array2) { }

	public static X509Crl CreateFromFile(string filename) { }

	public ArrayList get_Entries() { }

	public X509ExtensionCollection get_Extensions() { }

	public Byte[] get_Hash() { }

	public bool get_IsCurrent() { }

	public string get_IssuerName() { }

	public X509CrlEntry get_Item(int index) { }

	public X509CrlEntry get_Item(Byte[] serialNumber) { }

	public DateTime get_NextUpdate() { }

	public Byte[] get_RawData() { }

	public Byte[] get_Signature() { }

	public string get_SignatureAlgorithm() { }

	public DateTime get_ThisUpdate() { }

	public byte get_Version() { }

	public Byte[] GetBytes() { }

	public X509CrlEntry GetCrlEntry(X509Certificate x509) { }

	public X509CrlEntry GetCrlEntry(Byte[] serialNumber) { }

	private void Parse(Byte[] crl) { }

	public bool VerifySignature(AsymmetricAlgorithm aa) { }

	public bool VerifySignature(X509Certificate x509) { }

	internal bool VerifySignature(DSA dsa) { }

	internal bool VerifySignature(RSA rsa) { }

	public bool WasCurrent(DateTime instant) { }

}

