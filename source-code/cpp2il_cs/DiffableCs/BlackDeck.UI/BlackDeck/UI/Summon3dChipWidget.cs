namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class Summon3dChipWidget : BaseElement
{
	[CompilerGenerated]
	private struct <PlayAnimationAcceleration>d__13 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public Summon3dChipWidget <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <PlayAnimationExplosion>d__14 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public Summon3dChipWidget <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[SerializeField]
	private RectTransform root; //Field offset: 0x30
	[SerializeField]
	private float soundSkipFadeOutDuration; //Field offset: 0x38
	[SerializeField]
	private string chipEnvironmentPrefix; //Field offset: 0x40
	[SerializeField]
	private string defaultChip3DName; //Field offset: 0x48
	[Nullable(new IL2CPP_TYPE_U1[] {0, 2, 2})]
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"target", "fallback"})]
	private ValueTuple<Summon3dChipEnvironment, Summon3dChipEnvironment> _environments; //Field offset: 0x50
	private Summon3dChipEnvironment _environment; //Field offset: 0x60
	private Quaternion _idleAnimationRotation; //Field offset: 0x68
	private Nullable<Boolean> _isShow; //Field offset: 0x78

	public Summon3dChipWidget() { }

	private Summon3dChipEnvironment CreateEnvironment(string chip3DName) { }

	public void Hide() { }

	[AsyncStateMachine(typeof(<PlayAnimationAcceleration>d__13))]
	public UniTask PlayAnimationAcceleration(CancellationToken token) { }

	[AsyncStateMachine(typeof(<PlayAnimationExplosion>d__14))]
	public UniTask PlayAnimationExplosion(CancellationToken token) { }

	public void PlayAnimationIdle() { }

	public virtual void ResetElement() { }

	public void Setup(string chip3DName) { }

	public void Show() { }

	public void SkipAnimation() { }

}

