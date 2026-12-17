namespace System.Security.Cryptography;

public sealed class RSAEncryptionPadding : IEquatable<RSAEncryptionPadding>
{
	private static readonly RSAEncryptionPadding s_pkcs1; //Field offset: 0x0
	private static readonly RSAEncryptionPadding s_oaepSHA1; //Field offset: 0x8
	private static readonly RSAEncryptionPadding s_oaepSHA256; //Field offset: 0x10
	private static readonly RSAEncryptionPadding s_oaepSHA384; //Field offset: 0x18
	private static readonly RSAEncryptionPadding s_oaepSHA512; //Field offset: 0x20
	private RSAEncryptionPaddingMode _mode; //Field offset: 0x10
	private HashAlgorithmName _oaepHashAlgorithm; //Field offset: 0x18

	public RSAEncryptionPaddingMode Mode
	{
		 get { } //Length: 8
	}

	public HashAlgorithmName OaepHashAlgorithm
	{
		 get { } //Length: 8
	}

	public static RSAEncryptionPadding OaepSHA1
	{
		 get { } //Length: 88
	}

	public static RSAEncryptionPadding OaepSHA256
	{
		 get { } //Length: 88
	}

	public static RSAEncryptionPadding OaepSHA384
	{
		 get { } //Length: 88
	}

	public static RSAEncryptionPadding OaepSHA512
	{
		 get { } //Length: 88
	}

	public static RSAEncryptionPadding Pkcs1
	{
		 get { } //Length: 88
	}

	private static RSAEncryptionPadding() { }

	internal RSAEncryptionPadding() { }

	private RSAEncryptionPadding(RSAEncryptionPaddingMode mode, HashAlgorithmName oaepHashAlgorithm) { }

	private static int CombineHashCodes(int h1, int h2) { }

	public static RSAEncryptionPadding CreateOaep(HashAlgorithmName hashAlgorithm) { }

	public override bool Equals(RSAEncryptionPadding other) { }

	public virtual bool Equals(object obj) { }

	public RSAEncryptionPaddingMode get_Mode() { }

	public HashAlgorithmName get_OaepHashAlgorithm() { }

	public static RSAEncryptionPadding get_OaepSHA1() { }

	public static RSAEncryptionPadding get_OaepSHA256() { }

	public static RSAEncryptionPadding get_OaepSHA384() { }

	public static RSAEncryptionPadding get_OaepSHA512() { }

	public static RSAEncryptionPadding get_Pkcs1() { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(RSAEncryptionPadding left, RSAEncryptionPadding right) { }

	public static bool op_Inequality(RSAEncryptionPadding left, RSAEncryptionPadding right) { }

	public virtual string ToString() { }

}

