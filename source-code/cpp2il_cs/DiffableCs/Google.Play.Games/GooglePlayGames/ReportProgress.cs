namespace GooglePlayGames;

internal sealed class ReportProgress : MulticastDelegate
{

	public ReportProgress(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(string id, double progress, Action<Boolean> callback, AsyncCallback __callback, object object) { }

	public override void EndInvoke(IAsyncResult result) { }

	[NullableContext(1)]
	public override void Invoke(string id, double progress, Action<Boolean> callback) { }

}

