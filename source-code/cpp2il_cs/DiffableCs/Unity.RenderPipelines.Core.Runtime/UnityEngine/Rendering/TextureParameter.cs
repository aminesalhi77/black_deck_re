namespace UnityEngine.Rendering;

[DebuggerDisplay("{m_Value} ({m_OverrideState})")]
[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class TextureParameter : VolumeParameter<Texture>
{
	public TextureDimension dimension; //Field offset: 0x20

	public TextureParameter(Texture value, bool overrideState = false) { }

	public TextureParameter(Texture value, TextureDimension dimension, bool overrideState = false) { }

	public virtual int GetHashCode() { }

}

