using System.Runtime.InteropServices;

namespace System.Security.Permissions;

[Serializable]
[Obsolete("CAS support is not available with Silverlight applications.")]
[ComVisible(true)]
[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Constructor | AttributeTargets.Method, AllowMultiple = true, Inherited = false)]
public abstract class SecurityAttribute : Attribute
{
	private SecurityAction m_Action;

	private bool m_Unrestricted;

	public bool Unrestricted => false;

	public SecurityAction Action
	{
		set
		{
		}
	}

	protected SecurityAttribute(SecurityAction action)
	{
	}

	public abstract IPermission CreatePermission();
}
