namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(2)]
public class BattleAnimationEffect : BaseElement
{
	[CompilerGenerated]
	private struct <PlayAsync>d__6 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public BattleAnimationEffect <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <WaitForAnimationCompletion>d__8 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public BattleAnimationEffect <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[Nullable(1)]
	[SerializeField]
	private Animator animator; //Field offset: 0x30
	private readonly int _playTriggerHash; //Field offset: 0x38
	private readonly int _emptyStateHash; //Field offset: 0x3C
	private Action _callback; //Field offset: 0x40
	private Action _animationCallback; //Field offset: 0x48

	public BattleAnimationEffect() { }

	[CompilerGenerated]
	private bool <WaitForAnimationCompletion>b__8_0() { }

	private void AnimationCallback() { }

	public void Play(Action callback = null, Action animationCallback = null) { }

	[AsyncStateMachine(typeof(<PlayAsync>d__6))]
	public UniTask PlayAsync(CancellationToken token) { }

	public virtual void ResetElement() { }

	[AsyncStateMachine(typeof(<WaitForAnimationCompletion>d__8))]
	private UniTask WaitForAnimationCompletion(CancellationToken token) { }

}

