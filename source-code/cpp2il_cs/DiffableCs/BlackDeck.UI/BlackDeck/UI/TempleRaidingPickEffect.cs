namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class TempleRaidingPickEffect : BaseElement
{
	[CompilerGenerated]
	private struct <Play>d__4 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public TempleRaidingPickEffect <>4__this; //Field offset: 0x18
		[Nullable(0)]
		public TempleRaidingCell cell; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private static readonly int PlayTrigger; //Field offset: 0x0
	[SerializeField]
	private Animator pickaxeAnimation; //Field offset: 0x30
	[SerializeField]
	private Animator cellDestroyAnimation; //Field offset: 0x38
	private bool _inProgress; //Field offset: 0x40

	private static TempleRaidingPickEffect() { }

	public TempleRaidingPickEffect() { }

	private void OnDisable() { }

	[AsyncStateMachine(typeof(<Play>d__4))]
	public UniTask Play(TempleRaidingCell cell) { }

}

