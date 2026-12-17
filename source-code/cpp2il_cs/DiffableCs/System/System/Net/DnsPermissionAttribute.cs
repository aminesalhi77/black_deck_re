namespace System.Net;

[AttributeUsage(109, AllowMultiple = True, Inherited = False)]
public sealed class DnsPermissionAttribute : CodeAccessSecurityAttribute
{

	public DnsPermissionAttribute(SecurityAction action) { }

	public virtual IPermission CreatePermission() { }

}

