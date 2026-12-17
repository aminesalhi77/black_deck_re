namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class TownHallCardClassesPanel : BaseElement
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass23_0
	{
		public int classId; //Field offset: 0x10

		public <>c__DisplayClass23_0() { }

		[NullableContext(0)]
		internal bool <FindCardClassById>b__0(IDataModelCardClass cc) { }

	}

	[CompilerGenerated]
	private struct <UpgradeCardClassAsync>d__21 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public TownHallCardClassesPanel <>4__this; //Field offset: 0x18
		public CardClassType cardClass; //Field offset: 0x20
		public CancellationToken token; //Field offset: 0x28
		private Awaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const string PriceTextFormat = "<sprite name={0}> {1}"; //Field offset: 0x0
	[SerializeField]
	private TownHallCardClassItem[] cardClassItems; //Field offset: 0x30
	[SerializeField]
	[Space]
	private GameObject bottomPickState; //Field offset: 0x38
	[SerializeField]
	private GameObject bottomUpgradeState; //Field offset: 0x40
	[SerializeField]
	[Space]
	private TMP_Text upgradeInfoText; //Field offset: 0x48
	[SerializeField]
	private TownHallStatPanel currentStatPanel; //Field offset: 0x50
	[SerializeField]
	private TownHallStatPanel nextStatPanel; //Field offset: 0x58
	[SerializeField]
	private GameObject nextStatPanelState; //Field offset: 0x60
	[SerializeField]
	private GameObject arrowStatPanelState; //Field offset: 0x68
	[SerializeField]
	[Space]
	private GameObject upgradeButtonState; //Field offset: 0x70
	[SerializeField]
	private GameObject maxButtonState; //Field offset: 0x78
	[SerializeField]
	[Space]
	private TMP_Text priceText; //Field offset: 0x80
	[SerializeField]
	[Space]
	private ParticlePlay upgradeParticle; //Field offset: 0x88
	private IFeatureCardClasses _featureCardClasses; //Field offset: 0x90
	private CardClassType _selectedCardClass; //Field offset: 0x98
	private UniTask _upgradeTask; //Field offset: 0xA0

	public TownHallCardClassesPanel() { }

	[NullableContext(2)]
	private IDataModelCardClass FindCardClassById(CardClassType cardClass) { }

	public void OnClassPointsFindButtonClick() { }

	public virtual void OnCreate() { }

	private void OnItemSelected(CardClassType cardClass) { }

	public virtual void ResetElement() { }

	public void Setup() { }

	[AsyncStateMachine(typeof(<UpgradeCardClassAsync>d__21))]
	private UniTask UpgradeCardClassAsync(CardClassType cardClass, CancellationToken token) { }

	public void UpgradeCardClassTap() { }

}

