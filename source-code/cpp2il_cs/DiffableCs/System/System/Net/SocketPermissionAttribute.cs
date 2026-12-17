namespace System.Net;

[AttributeUsage(109, AllowMultiple = True, Inherited = False)]
public sealed class SocketPermissionAttribute : CodeAccessSecurityAttribute
{
	private string m_access; //Field offset: 0x18
	private string m_host; //Field offset: 0x20
	private string m_port; //Field offset: 0x28
	private string m_transport; //Field offset: 0x30

	public string Access
	{
		 get { } //Length: 8
		 set { } //Length: 96
	}

	public string Host
	{
		 get { } //Length: 8
		 set { } //Length: 96
	}

	public string Port
	{
		 get { } //Length: 8
		 set { } //Length: 96
	}

	public string Transport
	{
		 get { } //Length: 8
		 set { } //Length: 96
	}

	public SocketPermissionAttribute(SecurityAction action) { }

	internal void AlreadySet(string property) { }

	public virtual IPermission CreatePermission() { }

	public string get_Access() { }

	public string get_Host() { }

	public string get_Port() { }

	public string get_Transport() { }

	public void set_Access(string value) { }

	public void set_Host(string value) { }

	public void set_Port(string value) { }

	public void set_Transport(string value) { }

}

