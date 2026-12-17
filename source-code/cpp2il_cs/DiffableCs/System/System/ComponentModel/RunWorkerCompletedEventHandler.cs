namespace System.ComponentModel;

public sealed class RunWorkerCompletedEventHandler : MulticastDelegate
{

	public RunWorkerCompletedEventHandler(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(object sender, RunWorkerCompletedEventArgs e, AsyncCallback callback, object object) { }

	public override void EndInvoke(IAsyncResult result) { }

	public override void Invoke(object sender, RunWorkerCompletedEventArgs e) { }

}

