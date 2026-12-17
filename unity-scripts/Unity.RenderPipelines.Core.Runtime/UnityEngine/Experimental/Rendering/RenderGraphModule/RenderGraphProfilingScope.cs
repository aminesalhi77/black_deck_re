using System;
using UnityEngine.Rendering;

namespace UnityEngine.Experimental.Rendering.RenderGraphModule;

public struct RenderGraphProfilingScope(RenderGraph renderGraph, ProfilingSampler sampler) : IDisposable
{
	private bool m_Disposed = false;

	private ProfilingSampler m_Sampler = null;

	private RenderGraph m_RenderGraph = null;

	public void Dispose()
	{
	}

	private void Dispose(bool disposing)
	{
	}
}
