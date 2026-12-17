namespace System.Configuration;

public sealed class SettingsLoadedEventHandler : MulticastDelegate
{

	public SettingsLoadedEventHandler(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(object sender, SettingsLoadedEventArgs e, AsyncCallback callback, object object) { }

	public override void EndInvoke(IAsyncResult result) { }

	public override void Invoke(object sender, SettingsLoadedEventArgs e) { }

}

