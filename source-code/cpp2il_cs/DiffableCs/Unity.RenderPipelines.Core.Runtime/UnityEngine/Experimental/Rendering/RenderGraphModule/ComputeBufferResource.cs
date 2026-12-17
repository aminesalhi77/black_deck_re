namespace UnityEngine.Experimental.Rendering.RenderGraphModule;

[DebuggerDisplay("ComputeBufferResource ({desc.name})")]
[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
internal class ComputeBufferResource : RenderGraphResource<ComputeBufferDesc, ComputeBuffer>
{

	public ComputeBufferResource() { }

	public virtual void CreateGraphicsResource(string name = "") { }

	public virtual void CreatePooledGraphicsResource() { }

	public virtual string GetName() { }

	public virtual void LogCreation(RenderGraphLogger logger) { }

	public virtual void LogRelease(RenderGraphLogger logger) { }

	public virtual void ReleaseGraphicsResource() { }

	public virtual void ReleasePooledGraphicsResource(int frameIndex) { }

}

