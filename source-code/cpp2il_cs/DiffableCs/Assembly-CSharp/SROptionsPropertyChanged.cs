//Type is in global namespace

public sealed class SROptionsPropertyChanged : MulticastDelegate
{

	public SROptionsPropertyChanged(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(object sender, string propertyName, AsyncCallback callback, object object) { }

	public override void EndInvoke(IAsyncResult result) { }

	[NullableContext(1)]
	public override void Invoke(object sender, string propertyName) { }

}

