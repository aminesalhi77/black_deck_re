namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class MainMenuOffersList : BaseElement
{
	[CompilerGenerated]
	private struct <PlayAnimationRandom>d__12 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public CancellationToken token; //Field offset: 0x18
		[Nullable(0)]
		public MainMenuOfferItem item; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[SerializeField]
	private Transform itemsRoot; //Field offset: 0x30
	[SerializeField]
	[Space]
	private LeftMenuPanel dropDownMenuLogic; //Field offset: 0x38
	[SerializeField]
	private GameObject dropDownMenu; //Field offset: 0x40
	private IFeatureOffers _featureOffers; //Field offset: 0x48
	private IFeatureTutorial _featureTutorial; //Field offset: 0x50
	private readonly Dictionary<String, MainMenuOfferItem> _created; //Field offset: 0x58
	private List<String> _offers; //Field offset: 0x60
	private OfferDisplayArea _place; //Field offset: 0x68

	public MainMenuOffersList() { }

	private void Add(IDataOfferActive progress) { }

	public virtual void OnCreate() { }

	private void OnTutorialStageStart(IFeatureTutorialStage stage) { }

	[AsyncStateMachine(typeof(<PlayAnimationRandom>d__12))]
	private UniTask PlayAnimationRandom(MainMenuOfferItem item, CancellationToken token) { }

	public virtual void ResetElement() { }

	public void Setup(OfferDisplayArea place) { }

	private void UpdateActiveOffers() { }

}

