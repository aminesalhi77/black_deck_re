namespace System.Net;

[AttributeUsage(109, AllowMultiple = True, Inherited = False)]
public sealed class WebPermissionAttribute : CodeAccessSecurityAttribute
{
	private object m_accept; //Field offset: 0x18
	private object m_connect; //Field offset: 0x20

	public string Accept
	{
		 get { } //Length: 96
		 set { } //Length: 256
	}

	public string AcceptPattern
	{
		 get { } //Length: 212
		 set { } //Length: 448
	}

	public string Connect
	{
		 get { } //Length: 96
		 set { } //Length: 256
	}

	public string ConnectPattern
	{
		 get { } //Length: 212
		 set { } //Length: 448
	}

	public WebPermissionAttribute(SecurityAction action) { }

	public virtual IPermission CreatePermission() { }

	public string get_Accept() { }

	public string get_AcceptPattern() { }

	public string get_Connect() { }

	public string get_ConnectPattern() { }

	public void set_Accept(string value) { }

	public void set_AcceptPattern(string value) { }

	public void set_Connect(string value) { }

	public void set_ConnectPattern(string value) { }

}

