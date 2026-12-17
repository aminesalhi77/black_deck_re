namespace Mono.Security.X509;

public class PKCS12 : ICloneable
{
	internal class DeriveBytes
	{
		internal enum Purpose
		{
			Key = 0,
			IV = 1,
			MAC = 2,
		}

		private static Byte[] keyDiversifier; //Field offset: 0x0
		private static Byte[] ivDiversifier; //Field offset: 0x8
		private static Byte[] macDiversifier; //Field offset: 0x10
		private string _hashName; //Field offset: 0x10
		private int _iterations; //Field offset: 0x18
		private Byte[] _password; //Field offset: 0x20
		private Byte[] _salt; //Field offset: 0x28

		public string HashName
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		public int IterationCount
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		public Byte[] Password
		{
			 get { } //Length: 120
			 set { } //Length: 196
		}

		public Byte[] Salt
		{
			 get { } //Length: 120
			 set { } //Length: 188
		}

		private static DeriveBytes() { }

		public DeriveBytes() { }

		private void Adjust(Byte[] a, int aOff, Byte[] b) { }

		private Byte[] Derive(Byte[] diversifier, int n) { }

		public Byte[] DeriveIV(int size) { }

		public Byte[] DeriveKey(int size) { }

		public Byte[] DeriveMAC(int size) { }

		public string get_HashName() { }

		public int get_IterationCount() { }

		public Byte[] get_Password() { }

		public Byte[] get_Salt() { }

		public void set_HashName(string value) { }

		public void set_IterationCount(int value) { }

		public void set_Password(Byte[] value) { }

		public void set_Salt(Byte[] value) { }

	}

	public const string pbeWithSHAAnd128BitRC4 = "1.2.840.113549.1.12.1.1"; //Field offset: 0x0
	private const int recommendedIterationCount = 2000; //Field offset: 0x0
	public const string x509Crl = "1.2.840.113549.1.9.23.1"; //Field offset: 0x0
	public const int CryptoApiPasswordLimit = 32; //Field offset: 0x0
	public const string x509Certificate = "1.2.840.113549.1.9.22.1"; //Field offset: 0x0
	public const string safeContentsBag = "1.2.840.113549.1.12.10.1.6"; //Field offset: 0x0
	public const string secretBag = "1.2.840.113549.1.12.10.1.5"; //Field offset: 0x0
	public const string crlBag = "1.2.840.113549.1.12.10.1.4"; //Field offset: 0x0
	public const string sdsiCertificate = "1.2.840.113549.1.9.22.2"; //Field offset: 0x0
	public const string pkcs8ShroudedKeyBag = "1.2.840.113549.1.12.10.1.2"; //Field offset: 0x0
	public const string certBag = "1.2.840.113549.1.12.10.1.3"; //Field offset: 0x0
	public const string pbeWithSHAAnd40BitRC4 = "1.2.840.113549.1.12.1.2"; //Field offset: 0x0
	public const string pbeWithSHAAnd3KeyTripleDESCBC = "1.2.840.113549.1.12.1.3"; //Field offset: 0x0
	private static int password_max_length; //Field offset: 0x0
	public const string pbeWithSHAAnd128BitRC2CBC = "1.2.840.113549.1.12.1.5"; //Field offset: 0x0
	public const string pbeWithSHAAnd40BitRC2CBC = "1.2.840.113549.1.12.1.6"; //Field offset: 0x0
	public const string keyBag = "1.2.840.113549.1.12.10.1.1"; //Field offset: 0x0
	public const string pbeWithSHAAnd2KeyTripleDESCBC = "1.2.840.113549.1.12.1.4"; //Field offset: 0x0
	private Byte[] _password; //Field offset: 0x10
	private ArrayList _keyBags; //Field offset: 0x18
	private ArrayList _secretBags; //Field offset: 0x20
	private X509CertificateCollection _certs; //Field offset: 0x28
	private bool _keyBagsChanged; //Field offset: 0x30
	private bool _secretBagsChanged; //Field offset: 0x31
	private bool _certsChanged; //Field offset: 0x32
	private int _iterations; //Field offset: 0x34
	private ArrayList _safeBags; //Field offset: 0x38
	private RandomNumberGenerator _rng; //Field offset: 0x40

	public X509CertificateCollection Certificates
	{
		 get { } //Length: 1092
	}

	public int IterationCount
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public ArrayList Keys
	{
		 get { } //Length: 1796
	}

	public static int MaximumPasswordLength
	{
		 get { } //Length: 88
		 set { } //Length: 272
	}

	public string Password
	{
		 set { } //Length: 496
	}

	internal RandomNumberGenerator RNG
	{
		internal get { } //Length: 48
	}

	public ArrayList Secrets
	{
		 get { } //Length: 952
	}

	private static PKCS12() { }

	public PKCS12(Byte[] data, Byte[] password) { }

	public PKCS12() { }

	public PKCS12(Byte[] data) { }

	public PKCS12(Byte[] data, string password) { }

	public void AddCertificate(X509Certificate cert, IDictionary attributes) { }

	public void AddCertificate(X509Certificate cert) { }

	public void AddKeyBag(AsymmetricAlgorithm aa, IDictionary attributes) { }

	public void AddKeyBag(AsymmetricAlgorithm aa) { }

	public void AddPkcs8ShroudedKeyBag(AsymmetricAlgorithm aa) { }

	public void AddPkcs8ShroudedKeyBag(AsymmetricAlgorithm aa, IDictionary attributes) { }

	private void AddPrivateKey(PrivateKeyInfo pki) { }

	public void AddSecretBag(Byte[] secret, IDictionary attributes) { }

	public void AddSecretBag(Byte[] secret) { }

	private ASN1 CertificateSafeBag(X509Certificate x509, IDictionary attributes) { }

	public override object Clone() { }

	private bool Compare(Byte[] expected, Byte[] actual) { }

	private bool CompareAsymmetricAlgorithm(AsymmetricAlgorithm a1, AsymmetricAlgorithm a2) { }

	private void Decode(Byte[] data) { }

	public Byte[] Decrypt(string algorithmOid, Byte[] salt, int iterationCount, Byte[] encryptedData) { }

	public Byte[] Decrypt(EncryptedData ed) { }

	public Byte[] Encrypt(string algorithmOid, Byte[] salt, int iterationCount, Byte[] data) { }

	private ContentInfo EncryptedContentInfo(ASN1 safeBags, string algorithmOid) { }

	protected virtual void Finalize() { }

	public X509CertificateCollection get_Certificates() { }

	public int get_IterationCount() { }

	public ArrayList get_Keys() { }

	public static int get_MaximumPasswordLength() { }

	internal RandomNumberGenerator get_RNG() { }

	public ArrayList get_Secrets() { }

	public AsymmetricAlgorithm GetAsymmetricAlgorithm(IDictionary attrs) { }

	public IDictionary GetAttributes(X509Certificate cert) { }

	public IDictionary GetAttributes(AsymmetricAlgorithm aa) { }

	public Byte[] GetBytes() { }

	public X509Certificate GetCertificate(IDictionary attrs) { }

	private DSAParameters GetExistingParameters(out bool found) { }

	public Byte[] GetSecret(IDictionary attrs) { }

	private SymmetricAlgorithm GetSymmetricAlgorithm(string algorithmOid, Byte[] salt, int iterationCount) { }

	private ASN1 KeyBagSafeBag(AsymmetricAlgorithm aa, IDictionary attributes) { }

	private static Byte[] LoadFile(string filename) { }

	public static PKCS12 LoadFromFile(string filename, string password) { }

	public static PKCS12 LoadFromFile(string filename) { }

	private Byte[] MAC(Byte[] password, Byte[] salt, int iterations, Byte[] data) { }

	private ASN1 Pkcs8ShroudedKeyBagSafeBag(AsymmetricAlgorithm aa, IDictionary attributes) { }

	private void ReadSafeBag(ASN1 safeBag) { }

	public void RemoveCertificate(X509Certificate cert, IDictionary attrs) { }

	public void RemoveCertificate(X509Certificate cert) { }

	public void RemoveKeyBag(AsymmetricAlgorithm aa) { }

	public void RemovePkcs8ShroudedKeyBag(AsymmetricAlgorithm aa) { }

	public void RemoveSecretBag(Byte[] secret) { }

	public void SaveToFile(string filename) { }

	private ASN1 SecretBagSafeBag(Byte[] secret, IDictionary attributes) { }

	public void set_IterationCount(int value) { }

	public static void set_MaximumPasswordLength(int value) { }

	public void set_Password(string value) { }

}

