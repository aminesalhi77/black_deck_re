using System.Diagnostics;

namespace UnityEngine.Experimental.Rendering.RenderGraphModule;

[DebuggerDisplay("ComputeBuffer ({handle.index})")]
public struct ComputeBufferHandle
{
	private static ComputeBufferHandle s_NullHandle;

	internal ResourceHandle handle = default;

	public static ComputeBufferHandle nullHandle => default;

	internal ComputeBufferHandle(int handle, bool shared = false)
	{
	}

	public static implicit operator ComputeBuffer(ComputeBufferHandle buffer)
	{
		return null;
	}

	public bool IsValid()
	{
		return false;
	}
}
