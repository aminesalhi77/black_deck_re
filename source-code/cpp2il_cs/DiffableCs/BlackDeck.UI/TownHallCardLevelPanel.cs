//Type is in global namespace

[Nullable(0)]
[NullableContext(1)]
public class TownHallCardLevelPanel : BaseElement
{
	[CompilerGenerated]
	private struct <UpgradeAsync>d__22 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public TownHallCardLevelPanel <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const string UpgradeButtonTextFormat = "<size=115%><sprite name=CardLevelPoint></size> {0}"; //Field offset: 0x0
	[SerializeField]
	private TMP_Text tabInfoText; //Field offset: 0x30
	[SerializeField]
	private TMP_Text currentLevelText; //Field offset: 0x38
	[SerializeField]
	private CardLevelParamPanel upgradeParamPanel; //Field offset: 0x40
	[SerializeField]
	private TMP_Text infoText; //Field offset: 0x48
	[SerializeField]
	private GameObject upgradeButtonState; //Field offset: 0x50
	[SerializeField]
	private GameObject maxUpgradeButtonState; //Field offset: 0x58
	[SerializeField]
	private TMP_Text upgradePriceText; //Field offset: 0x60
	[SerializeField]
	private UpgradeLabelPanel[] labelEffectPanels; //Field offset: 0x68
	[SerializeField]
	private ParticlePlay upgradeParticle; //Field offset: 0x70
	[SerializeField]
	private float upgradeTextBounceDuration; //Field offset: 0x78
	private IFeatureCardLevelCap _featureCardLevelCap; //Field offset: 0x80
	private UniTask _upgradeTask; //Field offset: 0x88

	public TownHallCardLevelPanel() { }

	private void OnCardLevelCapUpgradedHandler() { }

	public virtual void OnCreate() { }

	public void OnFindTapHandler() { }

	public void OnUpgradePressHandler() { }

	public void OnUpgradeTapHandler() { }

	public virtual void ResetElement() { }

	public void Setup() { }

	private void UpdateCurrentLevelPanel() { }

	private void UpdateUpgradeButton() { }

	private void UpdateUpgradeLevelPanel() { }

	private void UpgradeAnimation() { }

	[AsyncStateMachine(typeof(<UpgradeAsync>d__22))]
	private UniTask UpgradeAsync(CancellationToken token) { }

}

