namespace Spine;

public class TransformConstraintTimeline : CurveTimeline
{
	private readonly int transformConstraintIndex;

	public override int FrameEntries => 0;

	public int TransformConstraintIndex => 0;

	public TransformConstraintTimeline(int frameCount, int bezierCount, int transformConstraintIndex)
		: base(0, 0, (string[])null)
	{
	}

	public void SetFrame(int frame, float time, float mixRotate, float mixX, float mixY, float mixScaleX, float mixScaleY, float mixShearY)
	{
	}

	public override void Apply(Skeleton skeleton, float lastTime, float time, ExposedList<Event> firedEvents, float alpha, MixBlend blend, MixDirection direction)
	{
	}

	public void GetCurveValue(out float rotate, out float x, out float y, out float scaleX, out float scaleY, out float shearY, float time)
	{
		rotate = default;
		x = default;
		y = default;
		scaleX = default;
		scaleY = default;
		shearY = default;
	}
}
