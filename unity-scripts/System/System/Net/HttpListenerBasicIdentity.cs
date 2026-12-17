using System.Security.Principal;

namespace System.Net;

public class HttpListenerBasicIdentity : GenericIdentity
{
	private string password;

	public virtual string Password => null;

	public HttpListenerBasicIdentity(string username, string password)
		: base(null, null)
	{
	}
}
