namespace SRDebugger;

public sealed class PinnedUiCanvasCreated : MulticastDelegate
{

	public PinnedUiCanvasCreated(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(RectTransform canvasTransform, AsyncCallback callback, object object) { }

	public override void EndInvoke(IAsyncResult result) { }

	[NullableContext(1)]
	public override void Invoke(RectTransform canvasTransform) { }

}

