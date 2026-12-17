namespace Mono.Security.X509;

public class PKCS5
{
	public const string pbeWithMD2AndDESCBC = "1.2.840.113549.1.5.1"; //Field offset: 0x0
	public const string pbeWithMD5AndDESCBC = "1.2.840.113549.1.5.3"; //Field offset: 0x0
	public const string pbeWithMD2AndRC2CBC = "1.2.840.113549.1.5.4"; //Field offset: 0x0
	public const string pbeWithMD5AndRC2CBC = "1.2.840.113549.1.5.6"; //Field offset: 0x0
	public const string pbeWithSHA1AndDESCBC = "1.2.840.113549.1.5.10"; //Field offset: 0x0
	public const string pbeWithSHA1AndRC2CBC = "1.2.840.113549.1.5.11"; //Field offset: 0x0

	public PKCS5() { }

}

