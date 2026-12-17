namespace System.Net;

public class NetworkCredential : ICredentials, ICredentialsByHost
{
	private string m_domain; //Field offset: 0x10
	private string m_userName; //Field offset: 0x18
	private SecureString m_password; //Field offset: 0x20

	public string Domain
	{
		 get { } //Length: 8
		 set { } //Length: 108
	}

	public string Password
	{
		 get { } //Length: 12
		 set { } //Length: 40
	}

	public SecureString SecurePassword
	{
		 get { } //Length: 28
		 set { } //Length: 132
	}

	public string UserName
	{
		 get { } //Length: 8
		 set { } //Length: 108
	}

	public NetworkCredential() { }

	public NetworkCredential(string userName, string password) { }

	public NetworkCredential(string userName, SecureString password) { }

	public NetworkCredential(string userName, string password, string domain) { }

	public NetworkCredential(string userName, SecureString password, string domain) { }

	public string get_Domain() { }

	public string get_Password() { }

	public SecureString get_SecurePassword() { }

	public string get_UserName() { }

	public override NetworkCredential GetCredential(Uri uri, string authType) { }

	public override NetworkCredential GetCredential(string host, int port, string authenticationType) { }

	internal string InternalGetDomain() { }

	internal string InternalGetDomainUserName() { }

	internal string InternalGetPassword() { }

	internal SecureString InternalGetSecurePassword() { }

	internal string InternalGetUserName() { }

	public void set_Domain(string value) { }

	public void set_Password(string value) { }

	public void set_SecurePassword(SecureString value) { }

	public void set_UserName(string value) { }

}

