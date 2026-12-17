using System.Security;
using System.Security.Permissions;

namespace System.Net;

[Serializable]
[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Constructor | AttributeTargets.Method, AllowMultiple = true, Inherited = false)]
public sealed class SocketPermissionAttribute : CodeAccessSecurityAttribute
{
	private string m_access;

	private string m_host;

	private string m_port;

	private string m_transport;

	public string Access
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public string Host
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public string Port
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public string Transport
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public SocketPermissionAttribute(SecurityAction action)
		: base((SecurityAction)0)
	{
	}

	public override IPermission CreatePermission()
	{
		return null;
	}

	internal void AlreadySet(string property)
	{
	}
}
