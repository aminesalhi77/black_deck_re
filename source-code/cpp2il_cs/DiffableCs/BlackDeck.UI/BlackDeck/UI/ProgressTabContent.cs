namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class ProgressTabContent : BaseElement
{
	[CompilerGenerated]
	private struct <SetupAsync>d__6 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public CancellationToken token; //Field offset: 0x10
		[Nullable(0)]
		public ProgressTabContent <>4__this; //Field offset: 0x18
		private Awaiter <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[SerializeField]
	private EffectScroll scrollRect; //Field offset: 0x30
	[SerializeField]
	private Transform rewardsRoot; //Field offset: 0x38
	private readonly List<ProgressItem> _progressRewards; //Field offset: 0x40
	private ProgressItem _currentReward; //Field offset: 0x48

	public ProgressTabContent() { }

	private IReadOnlyList<IDataModelItem> GetRewardProgressForRank(int rank) { }

	public virtual void ResetElement() { }

	public void Setup() { }

	[AsyncStateMachine(typeof(<SetupAsync>d__6))]
	private UniTaskVoid SetupAsync(CancellationToken token) { }

}

