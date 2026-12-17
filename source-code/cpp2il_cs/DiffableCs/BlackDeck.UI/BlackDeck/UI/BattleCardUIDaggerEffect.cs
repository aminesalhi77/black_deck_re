namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class BattleCardUIDaggerEffect : BaseElement
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass13_0
	{
		[Nullable(0)]
		public BattleCardUIDaggerEffect <>4__this; //Field offset: 0x10
		public float angleZ; //Field offset: 0x18

		public <>c__DisplayClass13_0() { }

		internal void <StartRotateAnimation>b__0() { }

	}

	[SerializeField]
	private RectTransform daggerImageRect; //Field offset: 0x30
	[SerializeField]
	private Image daggerImage; //Field offset: 0x38
	[SerializeField]
	private FixDirectionShadow fixDirectionShadow; //Field offset: 0x40
	[SerializeField]
	[Space]
	private float swingAngle; //Field offset: 0x48
	[SerializeField]
	private float swingDuration; //Field offset: 0x4C
	[SerializeField]
	private float appearDuration; //Field offset: 0x50
	[SerializeField]
	private float rotateDuration; //Field offset: 0x54
	private Tween _rotationTween; //Field offset: 0x58
	private Tween _swingTween; //Field offset: 0x60

	public BattleCardUIDaggerEffect() { }

	public virtual void ResetElement() { }

	private void ResetSwing(bool force = true) { }

	private void StartRotateAnimation(float angleZ, bool shouldScale) { }

	public void StartSwing(BattleTeamType selfTeamType, RectTransform target) { }

	private void StartSwingAnimation(float angleZ) { }

	public void StopSwing() { }

}

