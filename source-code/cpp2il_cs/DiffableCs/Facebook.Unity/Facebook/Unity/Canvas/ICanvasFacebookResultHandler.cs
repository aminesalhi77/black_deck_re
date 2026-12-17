namespace Facebook.Unity.Canvas;

internal interface ICanvasFacebookResultHandler : IFacebookResultHandler
{

	public void OnFacebookAuthResponseChange(ResultContainer resultContainer) { }

	public void OnHideUnity(bool hide) { }

	public void OnPayComplete(ResultContainer resultContainer) { }

	public void OnUrlResponse(string message) { }

}

