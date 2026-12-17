namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class RequestFragmentsMessagePanel : BaseMessagePanel
{
	[CompilerGenerated]
	private struct <RequestFragmentsSendHelpAsync>d__41 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public RequestFragmentsMessagePanel <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[SerializeField]
	private TMP_Text headerText; //Field offset: 0x58
	[SerializeField]
	[Space]
	private DownloadImage cardImage; //Field offset: 0x60
	[SerializeField]
	private Image cardBorderImage; //Field offset: 0x68
	[SerializeField]
	[Space]
	private GameObject glowEffect; //Field offset: 0x70
	[SerializeField]
	private GameObject infoButton; //Field offset: 0x78
	[SerializeField]
	private RectTransform infoButtonRect; //Field offset: 0x80
	[SerializeField]
	[Space]
	private TMP_Text fragmentCountText; //Field offset: 0x88
	[SerializeField]
	[Space]
	private SwapStateButton donateSwapStateButton; //Field offset: 0x90
	[SerializeField]
	private Image donateButtonLockImage; //Field offset: 0x98
	[SerializeField]
	private TMP_Text donateButtonText; //Field offset: 0xA0
	[SerializeField]
	[Space]
	private GameObject checkButton; //Field offset: 0xA8
	[SerializeField]
	private RectTransform checkButtonRect; //Field offset: 0xB0
	[SerializeField]
	[Space]
	private Slider progressSlider; //Field offset: 0xB8
	[SerializeField]
	private TMP_Text progressText; //Field offset: 0xC0
	[SerializeField]
	[Space]
	private UserButton userButton; //Field offset: 0xC8
	[SerializeField]
	[Space]
	private RectTransform bgRect; //Field offset: 0xD0
	[SerializeField]
	private EffectGradientText nameGoldEffect; //Field offset: 0xD8
	private readonly string _cardSpriteFormat; //Field offset: 0xE0
	private readonly string _progressFormat; //Field offset: 0xE8
	private IConfig _config; //Field offset: 0xF0
	private ILocalization _localization; //Field offset: 0xF8
	private IFeatureFragmentSummon _featureFragmentSummon; //Field offset: 0x100
	private IFeatureGuilds _featureGuilds; //Field offset: 0x108
	private IFeaturePreBattleWindows _featurePreBattleWindows; //Field offset: 0x110
	private IFeatureResources _featureResources; //Field offset: 0x118
	private IFeatureCardCollection _featureCardCollection; //Field offset: 0x120
	private IFeatureArena _featureArena; //Field offset: 0x128
	private IChatMessageFragmentsRequest _message; //Field offset: 0x130
	private bool _isMyRequest; //Field offset: 0x138
	private readonly float _bgOffsetX; //Field offset: 0x13C
	private readonly float _bgRotationY; //Field offset: 0x140
	private readonly string _localizeWindowsKey; //Field offset: 0x148
	private readonly string _localizeInfoKey; //Field offset: 0x150

	public RequestFragmentsMessagePanel() { }

	private void CheckDonateButtons(IConfigCard cardConfig, int shardsCount) { }

	private void DataEventGuildFragmentsHelpChangedHandler(IEventBase eventBase) { }

	private void DataEventGuildFragmentsSendEnd(IEventBase eventBase) { }

	public virtual float GetHeight(IBaseChatMessage chatMessage) { }

	public void OnCardFragmentButtonTap() { }

	public void OnCheckButtonTap() { }

	public virtual void OnCreate() { }

	public void OnDonateButtonTap() { }

	private void OnFragmentsSendHelpEnd(string helpId, IReadOnlyList<IDataModelItem> loot) { }

	public void OnInfoButtonTap() { }

	private void OnResourcesChanged() { }

	private void OnUserRoleChanged(bool isPromoted) { }

	[AsyncStateMachine(typeof(<RequestFragmentsSendHelpAsync>d__41))]
	private UniTask RequestFragmentsSendHelpAsync(CancellationToken token) { }

	public virtual void ResetElement() { }

	public virtual void Setup(IBaseChatMessage chatMessage) { }

}

