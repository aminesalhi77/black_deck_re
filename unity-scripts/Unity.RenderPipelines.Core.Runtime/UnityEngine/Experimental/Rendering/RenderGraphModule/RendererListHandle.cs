using System.Diagnostics;
using UnityEngine.Rendering;

namespace UnityEngine.Experimental.Rendering.RenderGraphModule;

[DebuggerDisplay("RendererList ({handle})")]
public struct RendererListHandle
{
	private bool m_IsValid = false;

	internal int handle { get; private set; } = 0;

	internal RendererListHandle(int handle)
	{
	}

	public static implicit operator int(RendererListHandle handle)
	{
		return 0;
	}

	public static implicit operator RendererList(RendererListHandle rendererList)
	{
		return default;
	}

	public bool IsValid()
	{
		return false;
	}
}
