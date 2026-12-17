namespace UnityEngine.Experimental.Rendering.RenderGraphModule;

[DebuggerDisplay("Resource ({GetType().Name}:{GetName()})")]
internal abstract class RenderGraphResource : IRenderGraphResource
{
	public DescType desc; //Field offset: 0x0
	[Nullable(1)]
	public ResType graphicsResource; //Field offset: 0x0

	protected RenderGraphResource`2() { }

	public virtual bool IsCreated() { }

	public virtual void ReleaseGraphicsResource() { }

	[NullableContext(1)]
	public virtual void Reset(IRenderGraphResourcePool pool) { }

}

