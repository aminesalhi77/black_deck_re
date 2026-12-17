namespace System.Configuration;

public sealed class SettingChangingEventHandler : MulticastDelegate
{

	public SettingChangingEventHandler(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(object sender, SettingChangingEventArgs e, AsyncCallback callback, object object) { }

	public override void EndInvoke(IAsyncResult result) { }

	public override void Invoke(object sender, SettingChangingEventArgs e) { }

}

