namespace System.Net;

public sealed class DnsPermission : CodeAccessPermission, IUnrestrictedPermission
{

	public DnsPermission(PermissionState state) { }

	public virtual IPermission Copy() { }

	public virtual void FromXml(SecurityElement securityElement) { }

	public virtual IPermission Intersect(IPermission target) { }

	public virtual bool IsSubsetOf(IPermission target) { }

	public override bool IsUnrestricted() { }

	public virtual SecurityElement ToXml() { }

}

