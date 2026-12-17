namespace System.Net;

public class Authorization
{
	private string m_Message;

	private bool m_Complete;

	private string[] m_ProtectionRealm;

	private string m_ConnectionGroupId;

	private bool m_MutualAuth;

	internal string ModuleAuthenticationType;

	public string Message => null;

	public string ConnectionGroupId => null;

	public bool Complete => false;

	public string[] ProtectionRealm
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public bool MutuallyAuthenticated
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public Authorization(string token)
	{
	}

	public Authorization(string token, bool finished)
	{
	}

	public Authorization(string token, bool finished, string connectionGroupId)
	{
	}

	internal Authorization(string token, bool finished, string connectionGroupId, bool mutualAuth)
	{
	}

	internal void SetComplete(bool complete)
	{
	}
}
