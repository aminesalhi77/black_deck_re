namespace Facebook.Unity;

internal interface IFacebookCallbackHandler
{

	public void OnAppRequestsComplete(string message) { }

	public void OnInitComplete(string message) { }

	public void OnLoginComplete(string message) { }

	public void OnShareLinkComplete(string message) { }

}

