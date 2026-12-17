namespace System.ComponentModel;

public sealed class DoWorkEventHandler : MulticastDelegate
{

	public DoWorkEventHandler(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(object sender, DoWorkEventArgs e, AsyncCallback callback, object object) { }

	public override void EndInvoke(IAsyncResult result) { }

	public override void Invoke(object sender, DoWorkEventArgs e) { }

}

