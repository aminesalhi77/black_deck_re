using System.Security;

namespace System.Net;

public class NetworkCredential : ICredentials, ICredentialsByHost
{
	private string m_domain;

	private string m_userName;

	private SecureString m_password;

	public string UserName
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public string Password
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public SecureString SecurePassword
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public string Domain
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public NetworkCredential()
	{
	}

	public NetworkCredential(string userName, string password)
	{
	}

	public NetworkCredential(string userName, SecureString password)
	{
	}

	public NetworkCredential(string userName, string password, string domain)
	{
	}

	public NetworkCredential(string userName, SecureString password, string domain)
	{
	}

	internal string InternalGetUserName()
	{
		return null;
	}

	internal string InternalGetPassword()
	{
		return null;
	}

	internal SecureString InternalGetSecurePassword()
	{
		return null;
	}

	internal string InternalGetDomain()
	{
		return null;
	}

	internal string InternalGetDomainUserName()
	{
		return null;
	}

	public NetworkCredential GetCredential(Uri uri, string authType)
	{
		return null;
	}

	public NetworkCredential GetCredential(string host, int port, string authenticationType)
	{
		return null;
	}
}
