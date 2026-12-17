namespace UnityEngine.Rendering;

public struct ProfilingScope : IDisposable
{

	[NullableContext(1)]
	public ProfilingScope(CommandBuffer cmd, ProfilingSampler sampler) { }

	public override void Dispose() { }

}

