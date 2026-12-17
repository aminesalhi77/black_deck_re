namespace UnityEngine.Experimental.Rendering.RenderGraphModule;

public struct RenderGraphExecution : IDisposable
{
	[Nullable(1)]
	private RenderGraph renderGraph; //Field offset: 0x0

	[NullableContext(1)]
	internal RenderGraphExecution(RenderGraph renderGraph) { }

	public override void Dispose() { }

}

