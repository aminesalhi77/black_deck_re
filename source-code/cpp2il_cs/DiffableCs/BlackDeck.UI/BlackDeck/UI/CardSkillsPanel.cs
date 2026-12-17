namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class CardSkillsPanel : BaseElement
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<SkillSlot, Boolean> <>9__18_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<SkillSlot, Boolean> <>9__18_1; //Field offset: 0x10
		[Nullable(0)]
		public static Func<SkillSlot, Int32> <>9__18_2; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <SortSlots>b__18_0(SkillSlot s) { }

		[NullableContext(0)]
		internal bool <SortSlots>b__18_1(SkillSlot s) { }

		[NullableContext(0)]
		internal int <SortSlots>b__18_2(SkillSlot s) { }

	}

	[SerializeField]
	private GameObject normalState; //Field offset: 0x30
	[SerializeField]
	private GameObject noSkillsState; //Field offset: 0x38
	[SerializeField]
	private Transform line1; //Field offset: 0x40
	[SerializeField]
	private Transform line2; //Field offset: 0x48
	[SerializeField]
	private bool isMayBeEmpty; //Field offset: 0x50
	[SerializeField]
	private bool isSmall; //Field offset: 0x51
	private IFeatureCardAbilityUpgrade _featureCardAbilityUpgrade; //Field offset: 0x58
	private IFeatureFoil _featureFoil; //Field offset: 0x60
	private IFeatureCardTraits _featureCardTraits; //Field offset: 0x68
	private bool _isSkills; //Field offset: 0x70
	private readonly List<SkillSlot> _slots; //Field offset: 0x78
	private bool _isLine2NotNull; //Field offset: 0x80
	private readonly int _skillsInLineGods; //Field offset: 0x84

	public bool IsSkills
	{
		 get { } //Length: 8
	}

	public CardSkillsPanel() { }

	public bool get_IsSkills() { }

	public virtual void OnCreate() { }

	public virtual void ResetElement() { }

	public void Setup(IDeckCard deckCard, bool isOnlyUpgraded = false) { }

	private void SortSlots() { }

}

