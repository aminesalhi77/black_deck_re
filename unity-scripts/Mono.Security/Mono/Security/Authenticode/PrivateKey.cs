using System.Security.Cryptography;

namespace Mono.Security.Authenticode;

public class PrivateKey
{
	private bool encrypted;

	private RSA rsa;

	private bool weak;

	private int keyType;

	public RSA RSA => null;

	public PrivateKey(byte[] data, string password)
	{
	}

	private byte[] DeriveKey(byte[] salt, string password)
	{
		return null;
	}

	private bool Decode(byte[] pvk, string password)
	{
		return false;
	}

	public static PrivateKey CreateFromFile(string filename)
	{
		return null;
	}

	public static PrivateKey CreateFromFile(string filename, string password)
	{
		return null;
	}
}
