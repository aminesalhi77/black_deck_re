namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GodsSummonButtonsPanel : BaseElement
{
	[CompilerGenerated]
	private struct <SummonItem>d__14 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public GodsSummonButtonsPanel <>4__this; //Field offset: 0x18
		public int amount; //Field offset: 0x20
		public ResourceType resource; //Field offset: 0x24
		public int price; //Field offset: 0x28
		public CancellationToken token; //Field offset: 0x30
		[Nullable(0)]
		private Awaiter<IReadOnlyList<ISummonItem>> <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const int SUMMON_COUNT = 1; //Field offset: 0x0
	private const int SUMMON_COUNT_N = 10; //Field offset: 0x0
	[SerializeField]
	private SummonButton summonButton1; //Field offset: 0x30
	[SerializeField]
	private SummonButton summonButton10; //Field offset: 0x38
	[SerializeField]
	[Space]
	private GameObject discountRightButton; //Field offset: 0x40
	[SerializeField]
	private TMP_Text discountRightButtonText; //Field offset: 0x48
	private IFeatureGodsSummon _featureGodsSummon; //Field offset: 0x50

	public GodsSummonButtonsPanel() { }

	public virtual void OnCreate() { }

	public void OnSummon10ButtonTap() { }

	public void OnSummon1ButtonTap() { }

	public virtual void ResetElement() { }

	public void Setup() { }

	private void SetupSummon10Button() { }

	private void SetupSummon1Button() { }

	[AsyncStateMachine(typeof(<SummonItem>d__14))]
	private UniTask SummonItem(int amount, ResourceType resource, int price, CancellationToken token) { }

}

