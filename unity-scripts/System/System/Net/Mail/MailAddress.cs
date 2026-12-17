using System.Net.Mime;
using System.Text;

namespace System.Net.Mail;

public class MailAddress
{
	private readonly Encoding _displayNameEncoding;

	private readonly string _displayName;

	private readonly string _userName;

	private readonly string _host;

	private static readonly EncodedStreamFactory s_encoderFactory;

	public string DisplayName => null;

	public string Address => null;

	private string SmtpAddress => null;

	internal MailAddress(string displayName, string userName, string domain)
	{
	}

	public MailAddress(string address)
	{
	}

	public MailAddress(string address, string displayName, Encoding displayNameEncoding)
	{
	}

	public override string ToString()
	{
		return null;
	}

	public override bool Equals(object value)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}
}
