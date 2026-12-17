namespace Facebook.Unity.Windows;

internal interface IWindowsFacebookImplementation : IFacebook, IFacebookWindows, IFacebookResultHandler
{
	void Tick();

	void Deinit();
}
