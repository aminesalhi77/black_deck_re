namespace System.Net.Configuration;

public sealed class SmtpNetworkElement : ConfigurationElement
{

	public string ClientDomain
	{
		 get { } //Length: 56
		 set { } //Length: 56
	}

	public bool DefaultCredentials
	{
		 get { } //Length: 56
		 set { } //Length: 56
	}

	public bool EnableSsl
	{
		 get { } //Length: 56
		 set { } //Length: 56
	}

	public string Host
	{
		 get { } //Length: 56
		 set { } //Length: 56
	}

	public string Password
	{
		 get { } //Length: 56
		 set { } //Length: 56
	}

	public int Port
	{
		 get { } //Length: 56
		 set { } //Length: 56
	}

	protected virtual ConfigurationPropertyCollection Properties
	{
		 get { } //Length: 56
	}

	public string TargetName
	{
		 get { } //Length: 56
		 set { } //Length: 56
	}

	public string UserName
	{
		 get { } //Length: 56
		 set { } //Length: 56
	}

	public SmtpNetworkElement() { }

	public string get_ClientDomain() { }

	public bool get_DefaultCredentials() { }

	public bool get_EnableSsl() { }

	public string get_Host() { }

	public string get_Password() { }

	public int get_Port() { }

	protected virtual ConfigurationPropertyCollection get_Properties() { }

	public string get_TargetName() { }

	public string get_UserName() { }

	protected virtual void PostDeserialize() { }

	public void set_ClientDomain(string value) { }

	public void set_DefaultCredentials(bool value) { }

	public void set_EnableSsl(bool value) { }

	public void set_Host(string value) { }

	public void set_Password(string value) { }

	public void set_Port(int value) { }

	public void set_TargetName(string value) { }

	public void set_UserName(string value) { }

}

