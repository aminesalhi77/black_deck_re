namespace UnityEngine.Experimental.Rendering.RenderGraphModule;

public struct ComputeBufferDesc
{
	public int count = 0;

	public int stride = 0;

	public ComputeBufferType type = ComputeBufferType.Default;

	public string name = null;

	public ComputeBufferDesc(int count, int stride)
	{
	}

	public ComputeBufferDesc(int count, int stride, ComputeBufferType type)
	{
	}

	public override int GetHashCode()
	{
		return 0;
	}
}
