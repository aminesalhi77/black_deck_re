namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class CardSkillUpgradeWindow : BaseCardUpgradeWindow
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass8_0
	{
		[Nullable(0)]
		public IDeckCard upgradeCard; //Field offset: 0x10
		[Nullable(0)]
		public IDeckCard oldCard; //Field offset: 0x18

		public <>c__DisplayClass8_0() { }

		[NullableContext(0)]
		internal UpgradeWindowData <OnCardAbilityUpgraded>b__0(AbilitySlot skill) { }

	}

	[CompilerGenerated]
	private struct <SendStatistics>d__13 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public CardSkillUpgradeWindow <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Dictionary<String, Int32> <addStatistics>5__2; //Field offset: 0x28
		private Awaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[SerializeField]
	protected TMP_Text titleText; //Field offset: 0x188
	private IFeatureCardAbilityUpgrade _featureCardAbilityUpgrade; //Field offset: 0x190
	private IFeatureTutorial _featureTutorial; //Field offset: 0x198
	private IFeatureCardCollection _featureCardCollection; //Field offset: 0x1A0

	public CardSkillUpgradeWindow() { }

	protected virtual void AfterClose() { }

	protected virtual void AfterOpen() { }

	private void OnCardAbilityUpgraded(IDataEventCardAbilityUpgraded eventData) { }

	public virtual void OnCreate() { }

	public void OnFindSkillTomeTap() { }

	protected virtual void OnOpen() { }

	public virtual void OnVisible() { }

	protected virtual void ResetWindow() { }

	[AsyncStateMachine(typeof(<SendStatistics>d__13))]
	private UniTask SendStatistics(CancellationToken token) { }

	private void SetupTitle() { }

	private void TriggerOpen() { }

}

