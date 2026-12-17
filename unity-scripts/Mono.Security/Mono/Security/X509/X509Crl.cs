using System;
using System.Collections;
using System.Security.Cryptography;

namespace Mono.Security.X509;

public class X509Crl
{
	public class X509CrlEntry
	{
		private byte[] sn;

		private DateTime revocationDate;

		private X509ExtensionCollection extensions;

		public byte[] SerialNumber => null;

		public DateTime RevocationDate => default;

		public X509ExtensionCollection Extensions => null;

		internal X509CrlEntry(byte[] serialNumber, DateTime revocationDate, X509ExtensionCollection extensions)
		{
		}

		internal X509CrlEntry(ASN1 entry)
		{
		}

		public byte[] GetBytes()
		{
			return null;
		}
	}

	private string issuer;

	private byte version;

	private DateTime thisUpdate;

	private DateTime nextUpdate;

	private ArrayList entries;

	private string signatureOID;

	private byte[] signature;

	private X509ExtensionCollection extensions;

	private byte[] encoded;

	private byte[] hash_value;

	public ArrayList Entries => null;

	public X509CrlEntry this[int index] => null;

	public X509CrlEntry this[byte[] serialNumber] => null;

	public X509ExtensionCollection Extensions => null;

	public byte[] Hash => null;

	public string IssuerName => null;

	public DateTime NextUpdate => default;

	public DateTime ThisUpdate => default;

	public string SignatureAlgorithm => null;

	public byte[] Signature => null;

	public byte[] RawData => null;

	public byte Version => 0;

	public bool IsCurrent => false;

	public X509Crl(byte[] crl)
	{
	}

	private void Parse(byte[] crl)
	{
	}

	public bool WasCurrent(DateTime instant)
	{
		return false;
	}

	public byte[] GetBytes()
	{
		return null;
	}

	private bool Compare(byte[] array1, byte[] array2)
	{
		return false;
	}

	public X509CrlEntry GetCrlEntry(X509Certificate x509)
	{
		return null;
	}

	public X509CrlEntry GetCrlEntry(byte[] serialNumber)
	{
		return null;
	}

	public bool VerifySignature(X509Certificate x509)
	{
		return false;
	}

	internal bool VerifySignature(DSA dsa)
	{
		return false;
	}

	internal bool VerifySignature(RSA rsa)
	{
		return false;
	}

	public bool VerifySignature(AsymmetricAlgorithm aa)
	{
		return false;
	}

	public static X509Crl CreateFromFile(string filename)
	{
		return null;
	}
}
