namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class BattleLuckFxController : BaseElement
{
	[CompilerGenerated]
	private struct <FadeIn>d__9 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public BattleLuckFxController <>4__this; //Field offset: 0x18
		private Awaiter <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <FadeOut>d__10 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public BattleLuckFxController <>4__this; //Field offset: 0x18
		private Awaiter <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ShowLuckAnimation>d__7 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public BattleLuckFxController <>4__this; //Field offset: 0x18
		public BattleTeamType teamType; //Field offset: 0x20
		public CancellationToken token; //Field offset: 0x28
		[Nullable(0)]
		private BattleAnimationEffect <luckAnimator>5__2; //Field offset: 0x30
		private Awaiter <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[SerializeField]
	private BattleAnimationEffect allyLuckAnimation; //Field offset: 0x30
	[SerializeField]
	private BattleAnimationEffect enemyLuckAnimation; //Field offset: 0x38
	[SerializeField]
	private Image fadeImage; //Field offset: 0x40
	[SerializeField]
	[Space]
	private float fadeSpeed; //Field offset: 0x48
	private readonly float _fadeDuration; //Field offset: 0x4C
	private Tween _fadeInTween; //Field offset: 0x50
	private Tween _fadeOutTween; //Field offset: 0x58

	public BattleLuckFxController() { }

	[AsyncStateMachine(typeof(<FadeIn>d__9))]
	private UniTask FadeIn() { }

	[AsyncStateMachine(typeof(<FadeOut>d__10))]
	private UniTask FadeOut() { }

	public virtual void ResetElement() { }

	[AsyncStateMachine(typeof(<ShowLuckAnimation>d__7))]
	public UniTask ShowLuckAnimation(BattleTeamType teamType, CancellationToken token) { }

}

