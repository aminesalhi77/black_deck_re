namespace System.Net;

public interface ICredentialsByHost
{

	public NetworkCredential GetCredential(string host, int port, string authenticationType) { }

}

