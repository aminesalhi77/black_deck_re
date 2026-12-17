namespace UnityEngine.Rendering;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class AnimationCurveParameter : VolumeParameter<AnimationCurve>
{

	public AnimationCurveParameter(AnimationCurve value, bool overrideState = false) { }

	public virtual object Clone() { }

	public virtual int GetHashCode() { }

	public virtual void Interp(AnimationCurve lhsCurve, AnimationCurve rhsCurve, float t) { }

	public virtual void SetValue(VolumeParameter parameter) { }

}

