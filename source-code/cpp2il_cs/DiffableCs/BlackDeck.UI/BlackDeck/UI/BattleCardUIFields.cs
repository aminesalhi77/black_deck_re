namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class BattleCardUIFields : BaseElement
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass69_0
	{
		public BattleCardUIDeflectEffectType type; //Field offset: 0x10

		public <>c__DisplayClass69_0() { }

		[NullableContext(0)]
		internal bool <GetCardUIDeflectEffectByType>b__0(BattleCardUIDeflectEffect e) { }

	}

	[Header("UI")]
	[SerializeField]
	[Space]
	private AttackTypeIcon attackTypeIcon; //Field offset: 0x30
	[SerializeField]
	private DownloadImage patternIcon; //Field offset: 0x38
	[SerializeField]
	[Space]
	private DownloadImage cageImage; //Field offset: 0x40
	[SerializeField]
	[Space]
	private GameObject bossLabel; //Field offset: 0x48
	[SerializeField]
	private GameObject dungeonBossLabel; //Field offset: 0x50
	[SerializeField]
	[Space]
	private GameObject leaderFrameObject; //Field offset: 0x58
	[SerializeField]
	private PanelCardRarity leaderFrame; //Field offset: 0x60
	[SerializeField]
	[Space]
	private CanvasGroup lightBorderCanvasGroup; //Field offset: 0x68
	[SerializeField]
	private RectTransform lightBorderRect; //Field offset: 0x70
	[SerializeField]
	private Image lightBorderImage; //Field offset: 0x78
	[SerializeField]
	[Space]
	private CanvasGroup cardCanvas; //Field offset: 0x80
	[SerializeField]
	private CanvasGroup blockCanvas; //Field offset: 0x88
	[SerializeField]
	private CanvasGroup dungeonBossShadowCanvas; //Field offset: 0x90
	[SerializeField]
	private GameObject blockNormalState; //Field offset: 0x98
	[SerializeField]
	private GameObject blockFrameState; //Field offset: 0xA0
	[SerializeField]
	private CanvasGroup blockInBattleCanvas; //Field offset: 0xA8
	[SerializeField]
	private RectTransform blockInBattleIcon; //Field offset: 0xB0
	[SerializeField]
	[Space]
	private CanvasGroup infoPanelCanvas; //Field offset: 0xB8
	[SerializeField]
	[Space]
	private CardHpBar cardHpBar; //Field offset: 0xC0
	[SerializeField]
	[Space]
	private CanvasGroup shield; //Field offset: 0xC8
	[SerializeField]
	[Space]
	private GameObject abilitiesIconBar; //Field offset: 0xD0
	[SerializeField]
	private BattleCardUIAbilityIcon[] abilityIcons; //Field offset: 0xD8
	[Header("Effects")]
	[SerializeField]
	[Space]
	private GameObject cardEffect; //Field offset: 0xE0
	[SerializeField]
	private TMP_Text effectLabel; //Field offset: 0xE8
	[SerializeField]
	[Space]
	private BattleCardUIDeflectEffect[] cardUIDeflectEffects; //Field offset: 0xF0
	[SerializeField]
	private BattleCardUIDaggerEffect cardUIDaggerEffect; //Field offset: 0xF8
	[SerializeField]
	[Space]
	private AdResurrectEffect adResurrect; //Field offset: 0x100
	[SerializeField]
	private Image adResurrectProgress; //Field offset: 0x108
	[SerializeField]
	[Space]
	private GameObject phaseOutEffect; //Field offset: 0x110
	[SerializeField]
	private TextMeshProUGUI phaseOutCounterText; //Field offset: 0x118
	[SerializeField]
	[Space]
	private GameObject godPhaseOutEffect; //Field offset: 0x120
	[SerializeField]
	private TextMeshProUGUI godPhaseOutCounterText; //Field offset: 0x128

	public GameObject AbilitiesIconBar
	{
		 get { } //Length: 8
	}

	public IReadOnlyList<BattleCardUIAbilityIcon> AbilityIcons
	{
		 get { } //Length: 8
	}

	public AdResurrectEffect AdResurrect
	{
		 get { } //Length: 8
	}

	public Image AdResurrectProgress
	{
		 get { } //Length: 8
	}

	public AttackTypeIcon AttackTypeIcon
	{
		 get { } //Length: 8
	}

	public CanvasGroup BlockCanvas
	{
		 get { } //Length: 8
	}

	public CanvasGroup BlockInBattleCanvas
	{
		 get { } //Length: 8
	}

	public RectTransform BlockInBattleIcon
	{
		 get { } //Length: 8
	}

	public GameObject BossLabel
	{
		 get { } //Length: 8
	}

	public DownloadImage CageImage
	{
		 get { } //Length: 8
	}

	public CanvasGroup CardCanvas
	{
		 get { } //Length: 8
	}

	public GameObject CardEffect
	{
		 get { } //Length: 8
	}

	public CardHpBar CardHpBar
	{
		 get { } //Length: 8
	}

	public GameObject DungeonBossLabel
	{
		 get { } //Length: 8
	}

	public CanvasGroup DungeonBossShadowCanvas
	{
		 get { } //Length: 8
	}

	public TMP_Text EffectLabel
	{
		 get { } //Length: 8
	}

	public TextMeshProUGUI GodPhaseOutCounterText
	{
		 get { } //Length: 8
	}

	public GameObject GodPhaseOutEffect
	{
		 get { } //Length: 8
	}

	public CanvasGroup InfoPanelCanvas
	{
		 get { } //Length: 8
	}

	public PanelCardRarity LeaderFrame
	{
		 get { } //Length: 8
	}

	public GameObject LeaderFrameObject
	{
		 get { } //Length: 8
	}

	public CanvasGroup LightBorderCanvasGroup
	{
		 get { } //Length: 8
	}

	public Image LightBorderImage
	{
		 get { } //Length: 8
	}

	public RectTransform LightBorderRect
	{
		 get { } //Length: 8
	}

	public DownloadImage PatternIcon
	{
		 get { } //Length: 8
	}

	public TextMeshProUGUI PhaseOutCounterText
	{
		 get { } //Length: 8
	}

	public GameObject PhaseOutEffect
	{
		 get { } //Length: 8
	}

	public CanvasGroup Shield
	{
		 get { } //Length: 8
	}

	public BattleCardUIFields() { }

	public GameObject get_AbilitiesIconBar() { }

	public IReadOnlyList<BattleCardUIAbilityIcon> get_AbilityIcons() { }

	public AdResurrectEffect get_AdResurrect() { }

	public Image get_AdResurrectProgress() { }

	public AttackTypeIcon get_AttackTypeIcon() { }

	public CanvasGroup get_BlockCanvas() { }

	public CanvasGroup get_BlockInBattleCanvas() { }

	public RectTransform get_BlockInBattleIcon() { }

	public GameObject get_BossLabel() { }

	public DownloadImage get_CageImage() { }

	public CanvasGroup get_CardCanvas() { }

	public GameObject get_CardEffect() { }

	public CardHpBar get_CardHpBar() { }

	public GameObject get_DungeonBossLabel() { }

	public CanvasGroup get_DungeonBossShadowCanvas() { }

	public TMP_Text get_EffectLabel() { }

	public TextMeshProUGUI get_GodPhaseOutCounterText() { }

	public GameObject get_GodPhaseOutEffect() { }

	public CanvasGroup get_InfoPanelCanvas() { }

	public PanelCardRarity get_LeaderFrame() { }

	public GameObject get_LeaderFrameObject() { }

	public CanvasGroup get_LightBorderCanvasGroup() { }

	public Image get_LightBorderImage() { }

	public RectTransform get_LightBorderRect() { }

	public DownloadImage get_PatternIcon() { }

	public TextMeshProUGUI get_PhaseOutCounterText() { }

	public GameObject get_PhaseOutEffect() { }

	public CanvasGroup get_Shield() { }

	public BattleCardUIDeflectEffect GetCardUIDeflectEffectByType(BattleCardUIDeflectEffectType type) { }

	public virtual void ResetElement() { }

	public void SetLeaderFrame(bool isLeader) { }

	public void StartDaggerSwing(BattleTeamType selfTeamType, RectTransform rect) { }

	public void StopDaggerSwing() { }

}

