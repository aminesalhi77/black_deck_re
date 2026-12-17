using UnityEngine.Rendering;
using UnityEngine.Rendering.RendererUtils;

namespace UnityEngine.Experimental.Rendering.RenderGraphModule;

internal struct RendererListResource
{
	public RendererListDesc desc = default;

	public RendererList rendererList = default;

	internal RendererListResource(in RendererListDesc desc)
	{
	}
}
