namespace System.Net;

public interface ICredentialPolicy
{

	public bool ShouldSendCredential(Uri challengeUri, WebRequest request, NetworkCredential credential, IAuthenticationModule authenticationModule) { }

}

