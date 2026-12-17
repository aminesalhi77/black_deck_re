using System.Collections;
using System.Security;
using System.Security.Permissions;

namespace System.Net;

[Serializable]
public sealed class SocketPermission : CodeAccessPermission, IUnrestrictedPermission
{
	private ArrayList m_acceptList;

	private ArrayList m_connectList;

	private bool m_noRestriction;

	public const int AllPorts = -1;

	public IEnumerator AcceptList => null;

	public IEnumerator ConnectList => null;

	public SocketPermission(PermissionState state)
	{
	}

	public SocketPermission(NetworkAccess access, TransportType transport, string hostName, int portNumber)
	{
	}

	public void AddPermission(NetworkAccess access, TransportType transport, string hostName, int portNumber)
	{
	}

	public override IPermission Copy()
	{
		return null;
	}

	public override IPermission Intersect(IPermission target)
	{
		return null;
	}

	private bool IntersectEmpty(SocketPermission permission)
	{
		return false;
	}

	private void Intersect(ArrayList list1, ArrayList list2, ArrayList result)
	{
	}

	public override bool IsSubsetOf(IPermission target)
	{
		return false;
	}

	private bool IsSubsetOf(ArrayList list1, ArrayList list2)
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

	private void ToXml(SecurityElement root, string childName, IEnumerator enumerator)
	{
	}

	public override void FromXml(SecurityElement securityElement)
	{
	}

	private void FromXml(ArrayList endpoints, NetworkAccess access)
	{
	}

	public override IPermission Union(IPermission target)
	{
		return null;
	}
}
