namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class RarityLabelPanel : BaseElement
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass10_0
	{
		public AbilityRarityType rarity; //Field offset: 0x10

		public <>c__DisplayClass10_0() { }

		[NullableContext(0)]
		internal bool <Setup>b__0(RaritySkillLabel r) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass9_0
	{
		public EquipmentRarity rarity; //Field offset: 0x10

		public <>c__DisplayClass9_0() { }

		[NullableContext(0)]
		internal bool <Setup>b__0(RarityEquipmentLabel r) { }

	}

	[NullableContext(0)]
	internal class RarityCardLabel
	{
		public RarityType rarityType; //Field offset: 0x10
		[Nullable(1)]
		public string label; //Field offset: 0x18
		public Color color; //Field offset: 0x20

		public RarityCardLabel() { }

	}

	[NullableContext(0)]
	internal class RarityEquipmentLabel
	{
		public EquipmentRarity rarityType; //Field offset: 0x10
		[Nullable(1)]
		public string label; //Field offset: 0x18
		public Color color; //Field offset: 0x20

		public RarityEquipmentLabel() { }

	}

	[NullableContext(0)]
	internal class RaritySkillLabel
	{
		public AbilityRarityType rarityType; //Field offset: 0x10
		[Nullable(1)]
		public string label; //Field offset: 0x18
		public Color color; //Field offset: 0x20

		public RaritySkillLabel() { }

	}

	[SerializeField]
	private TMP_Text labelText; //Field offset: 0x30
	[SerializeField]
	private Image coloredImage; //Field offset: 0x38
	[SerializeField]
	private RarityCardLabel[] rarities; //Field offset: 0x40
	[SerializeField]
	private RarityEquipmentLabel[] raritiesEquipment; //Field offset: 0x48
	[SerializeField]
	private RaritySkillLabel[] skillRarities; //Field offset: 0x50
	[SerializeField]
	private RarityType selectedRarity; //Field offset: 0x58
	private bool _isCard; //Field offset: 0x5C

	public RarityLabelPanel() { }

	[CompilerGenerated]
	[NullableContext(0)]
	private bool <Setup>b__8_0(RarityCardLabel r) { }

	private void OnEnable() { }

	public void OnInfoClick() { }

	public void Setup(RarityType rarity) { }

	public void Setup(EquipmentRarity rarity) { }

	public void Setup(AbilityRarityType rarity) { }

	public void Setup(IDeckCard deckCard) { }

}

