namespace Facebook.Unity;

internal interface IFacebookResultHandler
{

	public void OnAppRequestsComplete(ResultContainer resultContainer) { }

	public void OnGetAppLinkComplete(ResultContainer resultContainer) { }

	public void OnInitComplete(ResultContainer resultContainer) { }

	public void OnLoginComplete(ResultContainer resultContainer) { }

	public void OnLogoutComplete(ResultContainer resultContainer) { }

	public void OnShareLinkComplete(ResultContainer resultContainer) { }

}

