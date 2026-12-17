namespace Mono.Security.X509;

public class X509Stores
{
	public class Names
	{
		public const string Personal = "My";

		public const string OtherPeople = "AddressBook";

		public const string IntermediateCA = "CA";

		public const string TrustedRoot = "Trust";

		public const string Untrusted = "Disallowed";
	}

	private string _storePath;

	private bool _newFormat;

	private X509Store _personal;

	private X509Store _other;

	private X509Store _intermediate;

	private X509Store _trusted;

	private X509Store _untrusted;

	public X509Store Personal => null;

	public X509Store OtherPeople => null;

	public X509Store IntermediateCA => null;

	public X509Store TrustedRoot => null;

	public X509Store Untrusted => null;

	internal X509Stores(string path, bool newFormat)
	{
	}

	public void Clear()
	{
	}

	public X509Store Open(string storeName, bool create)
	{
		return null;
	}
}
