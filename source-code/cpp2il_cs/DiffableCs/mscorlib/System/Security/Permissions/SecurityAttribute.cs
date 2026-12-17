namespace System.Security.Permissions;

[AttributeUsage(109, AllowMultiple = True, Inherited = False)]
[ComVisible(True)]
[Obsolete("CAS support is not available with Silverlight applications.")]
public abstract class SecurityAttribute : Attribute
{
	private SecurityAction m_Action; //Field offset: 0x10
	private bool m_Unrestricted; //Field offset: 0x14

	public SecurityAction Action
	{
		 set { } //Length: 8
	}

	public bool Unrestricted
	{
		 get { } //Length: 8
	}

	protected SecurityAttribute(SecurityAction action) { }

	public abstract IPermission CreatePermission() { }

	public bool get_Unrestricted() { }

	public void set_Action(SecurityAction value) { }

}

