namespace UnityEngine.Rendering;

[DebuggerDisplay("{m_Value} ({m_OverrideState})")]
[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class NoInterpRenderTextureParameter : VolumeParameter<RenderTexture>
{

	public NoInterpRenderTextureParameter(RenderTexture value, bool overrideState = false) { }

	public virtual int GetHashCode() { }

}

