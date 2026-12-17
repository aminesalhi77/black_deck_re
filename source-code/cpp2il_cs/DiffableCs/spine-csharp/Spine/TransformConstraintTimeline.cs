namespace Spine;

public class TransformConstraintTimeline : CurveTimeline
{
	private readonly int transformConstraintIndex; //Field offset: 0x28

	public virtual int FrameEntries
	{
		 get { } //Length: 8
	}

	public int TransformConstraintIndex
	{
		 get { } //Length: 8
	}

	public TransformConstraintTimeline(int frameCount, int bezierCount, int transformConstraintIndex) { }

	[NullableContext(1)]
	public virtual void Apply(Skeleton skeleton, float lastTime, float time, ExposedList<Event> firedEvents, float alpha, MixBlend blend, MixDirection direction) { }

	public virtual int get_FrameEntries() { }

	public int get_TransformConstraintIndex() { }

	public void GetCurveValue(out float rotate, out float x, out float y, out float scaleX, out float scaleY, out float shearY, float time) { }

	public void SetFrame(int frame, float time, float mixRotate, float mixX, float mixY, float mixScaleX, float mixScaleY, float mixShearY) { }

}

