namespace UnityEngine.Experimental.Rendering;

[Nullable(0)]
[NullableContext(1)]
public class XRLayout
{
	[Nullable(new IL2CPP_TYPE_U1[] {1, 0, 1, 1})]
	private readonly List<ValueTuple`2<Camera, XRPass>> m_ActivePasses; //Field offset: 0x10

	public XRLayout() { }

	public void AddCamera(Camera camera, bool enableXR) { }

	internal void AddPass(Camera camera, XRPass xrPass) { }

	internal void Clear() { }

	public List<ValueTuple`2<Camera, XRPass>> GetActivePasses() { }

	internal void LogDebugInfo() { }

	public void ReconfigurePass(XRPass xrPass, Camera camera) { }

}

