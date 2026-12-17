using System.Security;
using System.Security.Permissions;

namespace System.Net;

[Serializable]
[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Constructor | AttributeTargets.Method, AllowMultiple = true, Inherited = false)]
public sealed class WebPermissionAttribute : CodeAccessSecurityAttribute
{
	private object m_accept;

	private object m_connect;

	public string Connect
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public string Accept
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public string ConnectPattern
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public string AcceptPattern
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public WebPermissionAttribute(SecurityAction action)
		: base((SecurityAction)0)
	{
	}

	public override IPermission CreatePermission()
	{
		return null;
	}
}
