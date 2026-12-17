using System.Runtime.InteropServices;
using System.Security.Claims;

namespace System.Security.Principal;

[Serializable]
[ComVisible(true)]
public class GenericPrincipal : ClaimsPrincipal
{
	private IIdentity m_identity;

	private string[] m_roles;

	public GenericPrincipal(IIdentity identity, string[] roles)
	{
	}
}
