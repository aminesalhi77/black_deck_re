namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class ArtifactInfo : BaseElement
{
	[CompilerGenerated]
	private struct <SetupAsync>d__55 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public CancellationToken token; //Field offset: 0x10
		[Nullable(0)]
		public ArtifactInfo <>4__this; //Field offset: 0x18
		private Awaiter <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private static Action<ArtifactInfo> OnClose; //Field offset: 0x0
	[SerializeField]
	private GameObject closeButtonState; //Field offset: 0x30
	[SerializeField]
	private TMP_Text setNameText; //Field offset: 0x38
	[SerializeField]
	private DownloadImage setIcon; //Field offset: 0x40
	[SerializeField]
	private ArtifactCard artifactCard; //Field offset: 0x48
	[SerializeField]
	private TMP_Text nameText; //Field offset: 0x50
	[SerializeField]
	private StatPanel mainStatPanel; //Field offset: 0x58
	[SerializeField]
	private StatBlock[] stats; //Field offset: 0x60
	[SerializeField]
	private TMP_Text setDescriptionText; //Field offset: 0x68
	[SerializeField]
	private TMP_Text infoText; //Field offset: 0x70
	[SerializeField]
	private CanvasGroup equipState; //Field offset: 0x78
	[SerializeField]
	private CanvasGroup unEquipState; //Field offset: 0x80
	[SerializeField]
	private GameObject setBonusTextState; //Field offset: 0x88
	[SerializeField]
	private GameObject actionState; //Field offset: 0x90
	[SerializeField]
	private GameObject equippedState; //Field offset: 0x98
	[SerializeField]
	private GameObject equipNormalState; //Field offset: 0xA0
	[SerializeField]
	private GameObject equipDisabledState; //Field offset: 0xA8
	[SerializeField]
	private GameObject upgradeNormalState; //Field offset: 0xB0
	[SerializeField]
	private GameObject upgradeDisabledState; //Field offset: 0xB8
	[SerializeField]
	private RectTransform equipTransform; //Field offset: 0xC0
	[SerializeField]
	private RectTransform upgradeTransform; //Field offset: 0xC8
	[SerializeField]
	private Image backGroundImage; //Field offset: 0xD0
	[SerializeField]
	private Image gradientImage; //Field offset: 0xD8
	[SerializeField]
	private RectTransform contentRectTransform; //Field offset: 0xE0
	[SerializeField]
	private GameObject titleBadState; //Field offset: 0xE8
	[SerializeField]
	private GameObject infoState; //Field offset: 0xF0
	[SerializeField]
	private EffectScroll scroll; //Field offset: 0xF8
	[SerializeField]
	private string attributeValueString; //Field offset: 0x100
	[SerializeField]
	private string setTitleString; //Field offset: 0x108
	[SerializeField]
	private string factionTitleString; //Field offset: 0x110
	[SerializeField]
	private string goodAttributeFormatString; //Field offset: 0x118
	[SerializeField]
	private string badAttributeFormatString; //Field offset: 0x120
	private IFeatureEquipmentCollection _featureEquipmentCollection; //Field offset: 0x128
	private IDeckCard _deckCard; //Field offset: 0x130
	private IDataModelEquipment _dataEquipment; //Field offset: 0x138
	private IDataModelEquipment _comparisonEquipment; //Field offset: 0x140
	private bool _isSellMode; //Field offset: 0x148
	private bool _isActionState; //Field offset: 0x149
	private bool _isSetBonus; //Field offset: 0x14A
	private string _namePart; //Field offset: 0x150
	private string _setDescriptionString; //Field offset: 0x158
	private UniTask _equip; //Field offset: 0x160

	public static event Action<ArtifactInfo> OnClose
	{
		[CompilerGenerated]
		 add { } //Length: 204
		[CompilerGenerated]
		 remove { } //Length: 204
	}

	public RectTransform ContentRectTransform
	{
		 get { } //Length: 8
	}

	public IDataModelEquipment DataEquipment
	{
		 get { } //Length: 8
	}

	public EffectScroll Scroll
	{
		 get { } //Length: 8
	}

	public TMP_Text SetDescriptionText
	{
		 get { } //Length: 8
	}

	public ArtifactInfo() { }

	[CompilerGenerated]
	[NullableContext(0)]
	private bool <Equip>b__64_0(IDataModelEquipment e) { }

	[CompilerGenerated]
	[NullableContext(0)]
	private bool <UpdateButtons>b__65_0(IConfigEquipmentLockSlot l) { }

	[CompilerGenerated]
	[NullableContext(0)]
	private bool <UpdateInfo>b__56_0(IDataModelEquipment s) { }

	[CompilerGenerated]
	public static void add_OnClose(Action<ArtifactInfo> value) { }

	private void Equip() { }

	private IDataModelEquipmentAttribute FindComparisonAttribute(IDataModelEquipmentAttribute attribute) { }

	public RectTransform get_ContentRectTransform() { }

	public IDataModelEquipment get_DataEquipment() { }

	public EffectScroll get_Scroll() { }

	public TMP_Text get_SetDescriptionText() { }

	private bool IsBadAttribute(IDataModelEquipmentAttribute attribute) { }

	public void OnCloseTap() { }

	public virtual void OnCreate() { }

	public void OnEquipDisabledTap() { }

	public void OnEquipTap() { }

	public void OnUnEquipTap() { }

	public void OnUpgradeDisabledTap() { }

	public void OnUpgradeTap() { }

	[CompilerGenerated]
	public static void remove_OnClose(Action<ArtifactInfo> value) { }

	public virtual void ResetElement() { }

	private void SetAttribute(StatPanel panel, IDataModelEquipmentAttribute attribute, IDataModelEquipmentAttribute comparisonAttribute, bool isVisible) { }

	private void SetAttribute(StatBlock stat, IDataModelEquipmentAttribute attribute, IDataModelEquipmentAttribute comparisonAttribute, bool isVisible) { }

	public void SetComparisonEquipment(IDataModelEquipment comparisonEquipment) { }

	private void SetInfoText() { }

	public void Setup(IDataModelEquipment dataEquipment, IDeckCard deckCard = null, IDataModelEquipment comparisonEquipment = null, bool isEquip = false, bool isSellMode = false, bool isSupportScroll = true) { }

	[AsyncStateMachine(typeof(<SetupAsync>d__55))]
	private UniTaskVoid SetupAsync(CancellationToken token) { }

	private void UpdateAttributes() { }

	private void UpdateButtons() { }

	public void UpdateInfo() { }

}

