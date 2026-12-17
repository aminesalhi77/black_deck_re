namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class SkillInfoPopUp : InfoPopUp
{
	[CompilerGenerated]
	private struct <SetupAsync>d__30 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public CancellationToken token; //Field offset: 0x18
		[Nullable(0)]
		public SkillInfoPopUp <>4__this; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[SerializeField]
	private DownloadImage iconImage; //Field offset: 0x1B8
	[SerializeField]
	protected TMP_Text buffsText; //Field offset: 0x1C0
	[SerializeField]
	protected TMP_Text buffsScrollText; //Field offset: 0x1C8
	[SerializeField]
	private GameObject buffsState; //Field offset: 0x1D0
	[SerializeField]
	private GameObject buffsScrollState; //Field offset: 0x1D8
	[SerializeField]
	private EffectScroll buffsScroll; //Field offset: 0x1E0
	[SerializeField]
	private InfoTransformationCardPanel transformationCard; //Field offset: 0x1E8
	[SerializeField]
	private OpenTextInfo openTextInfo; //Field offset: 0x1F0
	[SerializeField]
	private RectTransform buffsTextRect; //Field offset: 0x1F8
	[SerializeField]
	private RectTransform buffsScrollTextRect; //Field offset: 0x200
	[SerializeField]
	private string levelInfoString; //Field offset: 0x208
	[SerializeField]
	private string activeInfoLevelString; //Field offset: 0x210
	[SerializeField]
	private string passiveInfoLevelString; //Field offset: 0x218
	[SerializeField]
	private string updateInfoLevelString; //Field offset: 0x220
	[SerializeField]
	private int buffsScrollMinHeight; //Field offset: 0x228
	[SerializeField]
	[Space]
	private GameObject skillRarityPanel; //Field offset: 0x230
	[SerializeField]
	private RarityLabelPanel rarityLabelPanel; //Field offset: 0x238
	[SerializeField]
	[Space]
	private CardClassSkillPanel cardClassSkillPanel; //Field offset: 0x240
	private IFeatureCardInfo _featureCardInfo; //Field offset: 0x248
	private IFeatureCardCollection _featureCardCollection; //Field offset: 0x250
	private IDeckCard _deckCard; //Field offset: 0x258
	private IConfigCard _transformCardConfig; //Field offset: 0x260
	private float _infoTextDefaultRightMargin; //Field offset: 0x268
	private readonly Vector3[] _corners; //Field offset: 0x270
	private bool _isScroll; //Field offset: 0x278
	private int _scrollCount; //Field offset: 0x27C
	private int _scrollIndex; //Field offset: 0x280

	public SkillInfoPopUp() { }

	private void AppendGodStarCounter(StringBuilder stringBuilder, int rank, int index) { }

	private Vector2 GetPosition(RectTransform target, float paddingTop, float paddingBottom, int index, int count) { }

	protected virtual List<GameObject> GetTapGameObjects() { }

	private void OnCardDestroyed(string id) { }

	public virtual void OnCreate() { }

	protected virtual void ResetWindow() { }

	private void SetInfoTextRightMargin(float value) { }

	public void Setup(IDeckCard deckCard, IConfigAbilityBase skillData, AbilitySlot slotType, int level, int levelUp, bool isOneLevel, bool isLocked, bool isForceFirstLevelUpdate, RectTransform rect) { }

	[AsyncStateMachine(typeof(<SetupAsync>d__30))]
	private UniTask SetupAsync(CancellationToken token) { }

	private void SetupTransformCard(IConfigAbilityBase configAbility) { }

	private void ShowTransformCardInfo() { }

}

