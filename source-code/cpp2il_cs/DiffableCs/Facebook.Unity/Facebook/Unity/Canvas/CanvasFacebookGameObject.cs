namespace Facebook.Unity.Canvas;

internal class CanvasFacebookGameObject : FacebookGameObject, ICanvasFacebookCallbackHandler, IFacebookCallbackHandler
{

	protected ICanvasFacebookImplementation CanvasFacebookImpl
	{
		 get { } //Length: 108
	}

	public CanvasFacebookGameObject() { }

	protected ICanvasFacebookImplementation get_CanvasFacebookImpl() { }

	protected virtual void OnAwake() { }

	public override void OnFacebookAuthResponseChange(string message) { }

	public override void OnHideUnity(bool hide) { }

	public override void OnPayComplete(string result) { }

	public override void OnUrlResponse(string message) { }

}

