namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
internal class Summon3dChipEnvironment : PoolElement
{
	[CompilerGenerated]
	private struct <FadeOutAsync>d__24 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public AudioSource audioSource; //Field offset: 0x18
		public float duration; //Field offset: 0x20
		public CancellationToken token; //Field offset: 0x28
		private float <startVolume>5__2; //Field offset: 0x30
		private float <time>5__3; //Field offset: 0x34
		private Awaiter <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <PlayAnimationAcceleration>d__19 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public Summon3dChipEnvironment <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <PlayAnimationExplosion>d__20 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public Summon3dChipEnvironment <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <WaitForAnimationEnd>d__23 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public CancellationToken token; //Field offset: 0x18
		[Nullable(0)]
		public Animator animator; //Field offset: 0x20
		public int stateNameHash; //Field offset: 0x28
		private Awaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <WaitForAnimationStart>d__22 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public CancellationToken token; //Field offset: 0x18
		[Nullable(0)]
		public Animator animator; //Field offset: 0x20
		public int stateNameHash; //Field offset: 0x28
		private Awaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[NullableContext(0)]
	internal enum AnimationState
	{
		Idle = 0,
		Acceleration = 1,
		Explosion = 2,
		Fade = 3,
	}

	private static readonly int IdleAnimationHash; //Field offset: 0x0
	private static readonly int AccelerationAnimation; //Field offset: 0x4
	private static readonly int ExplosionAnimation; //Field offset: 0x8
	private static readonly int StartAnimation; //Field offset: 0xC
	[SerializeField]
	private Transform chipTransform; //Field offset: 0x50
	[SerializeField]
	private Animator chipAnimator; //Field offset: 0x58
	[SerializeField]
	private ParticlePlay idleVfx; //Field offset: 0x60
	[SerializeField]
	private ParticlePlay spawnVfx; //Field offset: 0x68
	[SerializeField]
	private ParticlePlay explosionVfx; //Field offset: 0x70
	[SerializeField]
	private float speed; //Field offset: 0x78
	private AnimationState _animationState; //Field offset: 0x7C
	[Nullable(2)]
	private AudioSource _audioSource; //Field offset: 0x80

	public Quaternion AnimationRotation
	{
		 get { } //Length: 28
	}

	public AnimationState State
	{
		 get { } //Length: 8
	}

	private static Summon3dChipEnvironment() { }

	public Summon3dChipEnvironment() { }

	public void EndAnimation(float soundSkipFadeOutDuration) { }

	[AsyncStateMachine(typeof(<FadeOutAsync>d__24))]
	private static UniTask FadeOutAsync(AudioSource audioSource, float duration, CancellationToken token) { }

	public Quaternion get_AnimationRotation() { }

	public AnimationState get_State() { }

	[AsyncStateMachine(typeof(<PlayAnimationAcceleration>d__19))]
	public UniTask PlayAnimationAcceleration(CancellationToken token) { }

	[AsyncStateMachine(typeof(<PlayAnimationExplosion>d__20))]
	public UniTask PlayAnimationExplosion(CancellationToken token) { }

	public void PlayAnimationIdle(Quaternion animationRotation) { }

	public virtual void ResetElement() { }

	private void Update() { }

	[AsyncStateMachine(typeof(<WaitForAnimationEnd>d__23))]
	private static UniTask WaitForAnimationEnd(Animator animator, int stateNameHash, CancellationToken token) { }

	[AsyncStateMachine(typeof(<WaitForAnimationStart>d__22))]
	private static UniTask WaitForAnimationStart(Animator animator, int stateNameHash, CancellationToken token) { }

}

