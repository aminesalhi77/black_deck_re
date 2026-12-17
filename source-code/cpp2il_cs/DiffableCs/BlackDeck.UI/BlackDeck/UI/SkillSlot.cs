namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class SkillSlot : PoolElement
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IAbilitiesObjects, Boolean> <>9__35_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <Setup>b__35_0(IAbilitiesObjects s) { }

	}

	[SerializeField]
	private GameObject normalState; //Field offset: 0x50
	[SerializeField]
	private GameObject emptyState; //Field offset: 0x58
	[SerializeField]
	protected GameObject levelState; //Field offset: 0x60
	[SerializeField]
	protected GameObject maxLevelState; //Field offset: 0x68
	[SerializeField]
	private GameObject heroState; //Field offset: 0x70
	[SerializeField]
	private GameObject lockState; //Field offset: 0x78
	[SerializeField]
	private GameObject lockTextState; //Field offset: 0x80
	[SerializeField]
	private GameObject lockFoilState; //Field offset: 0x88
	[SerializeField]
	private TMP_Text levelText; //Field offset: 0x90
	[SerializeField]
	private TMP_Text lockText; //Field offset: 0x98
	[SerializeField]
	private DownloadImage iconImage; //Field offset: 0xA0
	[SerializeField]
	private string levelString; //Field offset: 0xA8
	[SerializeField]
	private SkillView defaultSkillView; //Field offset: 0xB0
	[SerializeField]
	private SkillView heroSkillView; //Field offset: 0xB8
	[SerializeField]
	private SkillView foilSkillView; //Field offset: 0xC0
	[SerializeField]
	private SkillView traitSkillView; //Field offset: 0xC8
	private IFeatureCardAbilityUpgrade _featureCardAbilityUpgrade; //Field offset: 0xD0
	private IAbilitiesObjects _skillData; //Field offset: 0xD8
	private AbilitySlot _slotType; //Field offset: 0xE0
	private IDeckCard _deckCard; //Field offset: 0xE8
	private bool _isHeroStateNotNull; //Field offset: 0xF0
	private bool _isEmptyStateNotNull; //Field offset: 0xF1
	private bool _isLockStateNotNull; //Field offset: 0xF2
	private int _level; //Field offset: 0xF4
	private bool _isOneLevel; //Field offset: 0xF8
	protected bool IsLocked; //Field offset: 0xF9
	private bool _isActiveState; //Field offset: 0xFA
	protected int levelUp; //Field offset: 0xFC
	private bool _isForceFirstLevelUpdate; //Field offset: 0x100

	public bool IsActiveState
	{
		 get { } //Length: 8
	}

	public AbilitySlot SlotType
	{
		 get { } //Length: 8
	}

	public SkillSlot() { }

	public bool get_IsActiveState() { }

	public AbilitySlot get_SlotType() { }

	public virtual void OnCreate() { }

	public void OnShowInfo() { }

	public virtual void ResetElement() { }

	public override void Setup(IDeckCard deckCard, IAbilitiesObjects skillData, AbilitySlot slotType, int level, bool isOneLevel, bool isForceUnlock = false, bool isForceFirstLevelUpdate = false) { }

}

