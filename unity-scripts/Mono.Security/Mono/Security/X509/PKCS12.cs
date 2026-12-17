using System;
using System.Collections;
using System.Security.Cryptography;
using Mono.Security.Cryptography;

namespace Mono.Security.X509;

public class PKCS12 : ICloneable
{
	public class DeriveBytes
	{
		public enum Purpose
		{
			Key = 0,
			IV = 1,
			MAC = 2
		}

		private static byte[] keyDiversifier;

		private static byte[] ivDiversifier;

		private static byte[] macDiversifier;

		private string _hashName;

		private int _iterations;

		private byte[] _password;

		private byte[] _salt;

		public string HashName
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public int IterationCount
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public byte[] Password
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public byte[] Salt
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		private void Adjust(byte[] a, int aOff, byte[] b)
		{
		}

		private byte[] Derive(byte[] diversifier, int n)
		{
			return null;
		}

		public byte[] DeriveKey(int size)
		{
			return null;
		}

		public byte[] DeriveIV(int size)
		{
			return null;
		}

		public byte[] DeriveMAC(int size)
		{
			return null;
		}
	}

	public const string pbeWithSHAAnd128BitRC4 = "1.2.840.113549.1.12.1.1";

	public const string pbeWithSHAAnd40BitRC4 = "1.2.840.113549.1.12.1.2";

	public const string pbeWithSHAAnd3KeyTripleDESCBC = "1.2.840.113549.1.12.1.3";

	public const string pbeWithSHAAnd2KeyTripleDESCBC = "1.2.840.113549.1.12.1.4";

	public const string pbeWithSHAAnd128BitRC2CBC = "1.2.840.113549.1.12.1.5";

	public const string pbeWithSHAAnd40BitRC2CBC = "1.2.840.113549.1.12.1.6";

	public const string keyBag = "1.2.840.113549.1.12.10.1.1";

	public const string pkcs8ShroudedKeyBag = "1.2.840.113549.1.12.10.1.2";

	public const string certBag = "1.2.840.113549.1.12.10.1.3";

	public const string crlBag = "1.2.840.113549.1.12.10.1.4";

	public const string secretBag = "1.2.840.113549.1.12.10.1.5";

	public const string safeContentsBag = "1.2.840.113549.1.12.10.1.6";

	public const string x509Certificate = "1.2.840.113549.1.9.22.1";

	public const string sdsiCertificate = "1.2.840.113549.1.9.22.2";

	public const string x509Crl = "1.2.840.113549.1.9.23.1";

	private const int recommendedIterationCount = 2000;

	private byte[] _password;

	private ArrayList _keyBags;

	private ArrayList _secretBags;

	private X509CertificateCollection _certs;

	private bool _keyBagsChanged;

	private bool _secretBagsChanged;

	private bool _certsChanged;

	private int _iterations;

	private ArrayList _safeBags;

	private RandomNumberGenerator _rng;

	public const int CryptoApiPasswordLimit = 32;

	private static int password_max_length;

	public string Password
	{
		set
		{
		}
	}

	public int IterationCount
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public ArrayList Keys => null;

	public ArrayList Secrets => null;

	public X509CertificateCollection Certificates => null;

	internal RandomNumberGenerator RNG => null;

	public static int MaximumPasswordLength
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public PKCS12()
	{
	}

	public PKCS12(byte[] data)
	{
	}

	public PKCS12(byte[] data, string password)
	{
	}

	public PKCS12(byte[] data, byte[] password)
	{
	}

	private void Decode(byte[] data)
	{
	}

	~PKCS12()
	{
	}

	private bool Compare(byte[] expected, byte[] actual)
	{
		return false;
	}

	private SymmetricAlgorithm GetSymmetricAlgorithm(string algorithmOid, byte[] salt, int iterationCount)
	{
		return null;
	}

	public byte[] Decrypt(string algorithmOid, byte[] salt, int iterationCount, byte[] encryptedData)
	{
		return null;
	}

	public byte[] Decrypt(PKCS7.EncryptedData ed)
	{
		return null;
	}

	public byte[] Encrypt(string algorithmOid, byte[] salt, int iterationCount, byte[] data)
	{
		return null;
	}

	private DSAParameters GetExistingParameters(out bool found)
	{
		found = default;
		return default;
	}

	private void AddPrivateKey(PKCS8.PrivateKeyInfo pki)
	{
	}

	private void ReadSafeBag(ASN1 safeBag)
	{
	}

	private ASN1 Pkcs8ShroudedKeyBagSafeBag(AsymmetricAlgorithm aa, IDictionary attributes)
	{
		return null;
	}

	private ASN1 KeyBagSafeBag(AsymmetricAlgorithm aa, IDictionary attributes)
	{
		return null;
	}

	private ASN1 SecretBagSafeBag(byte[] secret, IDictionary attributes)
	{
		return null;
	}

	private ASN1 CertificateSafeBag(X509Certificate x509, IDictionary attributes)
	{
		return null;
	}

	private byte[] MAC(byte[] password, byte[] salt, int iterations, byte[] data)
	{
		return null;
	}

	public byte[] GetBytes()
	{
		return null;
	}

	private PKCS7.ContentInfo EncryptedContentInfo(ASN1 safeBags, string algorithmOid)
	{
		return null;
	}

	public void AddCertificate(X509Certificate cert)
	{
	}

	public void AddCertificate(X509Certificate cert, IDictionary attributes)
	{
	}

	public void RemoveCertificate(X509Certificate cert)
	{
	}

	public void RemoveCertificate(X509Certificate cert, IDictionary attrs)
	{
	}

	private bool CompareAsymmetricAlgorithm(AsymmetricAlgorithm a1, AsymmetricAlgorithm a2)
	{
		return false;
	}

	public void AddPkcs8ShroudedKeyBag(AsymmetricAlgorithm aa)
	{
	}

	public void AddPkcs8ShroudedKeyBag(AsymmetricAlgorithm aa, IDictionary attributes)
	{
	}

	public void RemovePkcs8ShroudedKeyBag(AsymmetricAlgorithm aa)
	{
	}

	public void AddKeyBag(AsymmetricAlgorithm aa)
	{
	}

	public void AddKeyBag(AsymmetricAlgorithm aa, IDictionary attributes)
	{
	}

	public void RemoveKeyBag(AsymmetricAlgorithm aa)
	{
	}

	public void AddSecretBag(byte[] secret)
	{
	}

	public void AddSecretBag(byte[] secret, IDictionary attributes)
	{
	}

	public void RemoveSecretBag(byte[] secret)
	{
	}

	public AsymmetricAlgorithm GetAsymmetricAlgorithm(IDictionary attrs)
	{
		return null;
	}

	public byte[] GetSecret(IDictionary attrs)
	{
		return null;
	}

	public X509Certificate GetCertificate(IDictionary attrs)
	{
		return null;
	}

	public IDictionary GetAttributes(AsymmetricAlgorithm aa)
	{
		return null;
	}

	public IDictionary GetAttributes(X509Certificate cert)
	{
		return null;
	}

	public void SaveToFile(string filename)
	{
	}

	public object Clone()
	{
		return null;
	}

	private static byte[] LoadFile(string filename)
	{
		return null;
	}

	public static PKCS12 LoadFromFile(string filename)
	{
		return null;
	}

	public static PKCS12 LoadFromFile(string filename, string password)
	{
		return null;
	}
}
