namespace SRF.Helpers;

public sealed class PropertyValueChangedHandler : MulticastDelegate
{

	public PropertyValueChangedHandler(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(PropertyReference property, AsyncCallback callback, object object) { }

	public override void EndInvoke(IAsyncResult result) { }

	[NullableContext(1)]
	public override void Invoke(PropertyReference property) { }

}

