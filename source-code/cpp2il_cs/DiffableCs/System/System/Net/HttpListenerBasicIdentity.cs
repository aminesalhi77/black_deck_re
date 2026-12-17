namespace System.Net;

public class HttpListenerBasicIdentity : GenericIdentity
{
	private string password; //Field offset: 0x88

	public override string Password
	{
		 get { } //Length: 8
	}

	public HttpListenerBasicIdentity(string username, string password) { }

	public override string get_Password() { }

}

