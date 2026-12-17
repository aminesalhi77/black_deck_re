using System.Security;
using System.Security.Permissions;

namespace System.Net;

[Serializable]
public sealed class DnsPermission : CodeAccessPermission, IUnrestrictedPermission
{
	public DnsPermission(PermissionState state)
	{
	}

	public override IPermission Copy()
	{
		return null;
	}

	public override void FromXml(SecurityElement securityElement)
	{
	}

	public override IPermission Intersect(IPermission target)
	{
		return null;
	}

	public override bool IsSubsetOf(IPermission target)
	{
		return false;
	}

	public bool IsUnrestricted()
	{
		return false;
	}

	public override SecurityElement ToXml()
	{
		return null;
	}
}
