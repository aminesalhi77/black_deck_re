namespace UnityEngine.Experimental.Rendering.RenderGraphModule;

public sealed class RenderFunc : MulticastDelegate
{

	public RenderFunc`1(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(PassData data, RenderGraphContext renderGraphContext, AsyncCallback callback, object object) { }

	public override void EndInvoke(IAsyncResult result) { }

	[NullableContext(1)]
	public override void Invoke(PassData data, RenderGraphContext renderGraphContext) { }

}

