using System.Security.Cryptography;

namespace Mono.Security.Cryptography;

public sealed class CryptoConvert
{
	private static int ToInt32LE(byte[] bytes, int offset)
	{
		return 0;
	}

	private static uint ToUInt32LE(byte[] bytes, int offset)
	{
		return 0u;
	}

	private static byte[] Trim(byte[] array)
	{
		return null;
	}

	public static RSA FromCapiPrivateKeyBlob(byte[] blob)
	{
		return null;
	}

	public static RSA FromCapiPrivateKeyBlob(byte[] blob, int offset)
	{
		return null;
	}

	private static RSAParameters GetParametersFromCapiPrivateKeyBlob(byte[] blob, int offset)
	{
		return default;
	}

	public static string ToHex(byte[] input)
	{
		return null;
	}

	private static byte FromHexChar(char c)
	{
		return 0;
	}

	public static byte[] FromHex(string hex)
	{
		return null;
	}
}
