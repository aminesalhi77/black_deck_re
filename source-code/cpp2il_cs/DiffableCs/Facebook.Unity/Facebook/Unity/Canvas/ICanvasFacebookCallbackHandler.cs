namespace Facebook.Unity.Canvas;

internal interface ICanvasFacebookCallbackHandler : IFacebookCallbackHandler
{

	public void OnFacebookAuthResponseChange(string message) { }

	public void OnHideUnity(bool hide) { }

	public void OnPayComplete(string message) { }

	public void OnUrlResponse(string message) { }

}

