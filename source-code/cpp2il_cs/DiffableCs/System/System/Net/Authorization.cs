namespace System.Net;

public class Authorization
{
	private string m_Message; //Field offset: 0x10
	private bool m_Complete; //Field offset: 0x18
	private String[] m_ProtectionRealm; //Field offset: 0x20
	private string m_ConnectionGroupId; //Field offset: 0x28
	private bool m_MutualAuth; //Field offset: 0x30
	internal string ModuleAuthenticationType; //Field offset: 0x38

	public bool Complete
	{
		 get { } //Length: 8
	}

	public string ConnectionGroupId
	{
		 get { } //Length: 8
	}

	public string Message
	{
		 get { } //Length: 8
	}

	public bool MutuallyAuthenticated
	{
		 get { } //Length: 32
		 set { } //Length: 12
	}

	public String[] ProtectionRealm
	{
		 get { } //Length: 8
		 set { } //Length: 128
	}

	public Authorization(string token) { }

	public Authorization(string token, bool finished) { }

	public Authorization(string token, bool finished, string connectionGroupId) { }

	internal Authorization(string token, bool finished, string connectionGroupId, bool mutualAuth) { }

	public bool get_Complete() { }

	public string get_ConnectionGroupId() { }

	public string get_Message() { }

	public bool get_MutuallyAuthenticated() { }

	public String[] get_ProtectionRealm() { }

	public void set_MutuallyAuthenticated(bool value) { }

	public void set_ProtectionRealm(String[] value) { }

	internal void SetComplete(bool complete) { }

}

