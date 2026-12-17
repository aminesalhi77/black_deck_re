namespace System.Security.Permissions;

[AttributeUsage(109, AllowMultiple = True, Inherited = False)]
[ComVisible(True)]
[Obsolete("CAS support is not available with Silverlight applications.")]
public abstract class CodeAccessSecurityAttribute : SecurityAttribute
{

	protected CodeAccessSecurityAttribute(SecurityAction action) { }

}

