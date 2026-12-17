namespace Facebook.Unity.Windows;

internal interface IWindowsFacebookImplementation : IFacebook, IFacebookWindows, IFacebookResultHandler
{

	public void Deinit() { }

	public void Tick() { }

}

