namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class GodsSummoningResultWindow : BaseWindowWithData<GodsSummoningResultWindowData>
{
	[CompilerGenerated]
	private struct <OnSummon>d__15 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public GodsSummoningResultWindow <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		[Nullable(0)]
		private Awaiter<IReadOnlyList<ISummonItem>> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SetupAsync>d__16 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public CancellationToken token; //Field offset: 0x18
		[Nullable(0)]
		public GodsSummoningResultWindow <>4__this; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[SerializeField]
	private DownloadImage backgroundImage; //Field offset: 0x120
	[Header("Controller")]
	[SerializeField]
	private RectTransform scrollContentRect; //Field offset: 0x128
	[SerializeField]
	private EffectScroll scrollRect; //Field offset: 0x130
	[SerializeField]
	[Space]
	private SummonButton summonButton; //Field offset: 0x138
	private readonly List<GodsSummonCardUI> _summonCards; //Field offset: 0x140
	private IFeatureGodsSummon _featureGodsSummon; //Field offset: 0x148
	private IFeatureTutorial _featureTutorial; //Field offset: 0x150

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public GodsSummoningResultWindow() { }

	public virtual WindowType get_WindowType() { }

	public virtual void OnCreate() { }

	protected virtual void OnOpen() { }

	[AsyncStateMachine(typeof(<OnSummon>d__15))]
	private UniTask OnSummon(CancellationToken token) { }

	protected virtual void ResetWindow() { }

	private void Setup(IReadOnlyList<ISummonItem> summonItems) { }

	[AsyncStateMachine(typeof(<SetupAsync>d__16))]
	private UniTask SetupAsync(CancellationToken token) { }

	private void SetupSummonButton() { }

	public void SummonClick() { }

}

