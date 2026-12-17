using System.Collections.Generic;
using System.Security.Claims;

namespace System.Security.Principal;

[Serializable]
public class GenericIdentity : ClaimsIdentity
{
	private readonly string m_name;

	private readonly string m_type;

	public override IEnumerable<Claim> Claims => null;

	public override string Name => null;

	public override string AuthenticationType => null;

	public GenericIdentity(string name, string type)
	{
	}

	private GenericIdentity()
	{
	}

	protected GenericIdentity(GenericIdentity identity)
	{
	}

	public override ClaimsIdentity Clone()
	{
		return null;
	}

	private void AddNameClaim()
	{
	}
}
