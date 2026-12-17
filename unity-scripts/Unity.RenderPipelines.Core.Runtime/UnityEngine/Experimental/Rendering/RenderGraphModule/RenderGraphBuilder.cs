using System;

namespace UnityEngine.Experimental.Rendering.RenderGraphModule;

public struct RenderGraphBuilder : IDisposable
{
	private RenderGraphPass m_RenderPass = null;

	private RenderGraphResourceRegistry m_Resources = null;

	private RenderGraph m_RenderGraph = null;

	private bool m_Disposed = false;

	public TextureHandle UseColorBuffer(in TextureHandle input, int index)
	{
		return default;
	}

	public TextureHandle UseDepthBuffer(in TextureHandle input, DepthAccess flags)
	{
		return default;
	}

	public TextureHandle ReadTexture(in TextureHandle input)
	{
		return default;
	}

	public TextureHandle WriteTexture(in TextureHandle input)
	{
		return default;
	}

	public TextureHandle ReadWriteTexture(in TextureHandle input)
	{
		return default;
	}

	public TextureHandle CreateTransientTexture(in TextureDesc desc)
	{
		return default;
	}

	public TextureHandle CreateTransientTexture(in TextureHandle texture)
	{
		return default;
	}

	public RendererListHandle UseRendererList(in RendererListHandle input)
	{
		return default;
	}

	public ComputeBufferHandle ReadComputeBuffer(in ComputeBufferHandle input)
	{
		return default;
	}

	public ComputeBufferHandle WriteComputeBuffer(in ComputeBufferHandle input)
	{
		return default;
	}

	public ComputeBufferHandle CreateTransientComputeBuffer(in ComputeBufferDesc desc)
	{
		return default;
	}

	public ComputeBufferHandle CreateTransientComputeBuffer(in ComputeBufferHandle computebuffer)
	{
		return default;
	}

	public void SetRenderFunc<PassData>(RenderFunc<PassData> renderFunc) where PassData : class, new()
	{
	}

	public void EnableAsyncCompute(bool value)
	{
	}

	public void AllowPassCulling(bool value)
	{
	}

	public void Dispose()
	{
	}

	public void AllowRendererListCulling(bool value)
	{
	}

	public RendererListHandle DependsOn(in RendererListHandle input)
	{
		return default;
	}

	internal RenderGraphBuilder(RenderGraphPass renderPass, RenderGraphResourceRegistry resources, RenderGraph renderGraph)
	{
	}

	private void Dispose(bool disposing)
	{
	}

	private void CheckResource(in ResourceHandle res, bool dontCheckTransientReadWrite = false)
	{
	}

	internal void GenerateDebugData(bool value)
	{
	}
}
