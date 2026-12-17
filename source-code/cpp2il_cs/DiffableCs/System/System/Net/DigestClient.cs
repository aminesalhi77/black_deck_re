namespace System.Net;

internal class DigestClient : IAuthenticationModule
{
	private static readonly Hashtable cache; //Field offset: 0x0

	public override string AuthenticationType
	{
		 get { } //Length: 64
	}

	private static Hashtable Cache
	{
		private get { } //Length: 356
	}

	public override bool CanPreAuthenticate
	{
		 get { } //Length: 8
	}

	private static DigestClient() { }

	public DigestClient() { }

	public override Authorization Authenticate(string challenge, WebRequest webRequest, ICredentials credentials) { }

	private static void CheckExpired(int count) { }

	public override string get_AuthenticationType() { }

	private static Hashtable get_Cache() { }

	public override bool get_CanPreAuthenticate() { }

	public override Authorization PreAuthenticate(WebRequest webRequest, ICredentials credentials) { }

}

