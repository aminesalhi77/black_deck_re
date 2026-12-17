namespace Facebook.Unity.Windows;

internal class WindowsFacebookGameObject : FacebookGameObject, IFacebookCallbackHandler
{

	protected IWindowsFacebookImplementation WindowsFacebookImpl
	{
		 get { } //Length: 108
	}

	public WindowsFacebookGameObject() { }

	protected IWindowsFacebookImplementation get_WindowsFacebookImpl() { }

	protected virtual void OnAwake() { }

	public void OnDestroy() { }

	public void Update() { }

}

