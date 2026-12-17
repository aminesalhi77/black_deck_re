namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class InfoBlock : BaseElement
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass31_0
	{
		[Nullable(0)]
		public ItemSlot slot; //Field offset: 0x10

		public <>c__DisplayClass31_0() { }

		[NullableContext(0)]
		internal bool <OnItemTap>b__0(Slot s) { }

		[NullableContext(0)]
		internal bool <OnItemTap>b__1(Slot s) { }

	}

	[Header("Upgrade State")]
	[SerializeField]
	private GameObject upgradeState; //Field offset: 0x30
	[SerializeField]
	private GameObject visibleArtifactsUpgradeState; //Field offset: 0x38
	[SerializeField]
	private CardSkillsPanel upgradeSkillsPanel; //Field offset: 0x40
	[SerializeField]
	private GameObject upgradeSkillsState; //Field offset: 0x48
	[SerializeField]
	private SwapStateButton upgradeSkillsButton; //Field offset: 0x50
	[SerializeField]
	private GameObject notificationUpgradeSkillsState; //Field offset: 0x58
	[SerializeField]
	private ItemSlotsPanel upgradeItemSlotsPanel; //Field offset: 0x60
	[SerializeField]
	private GameObject lockArtifactsState; //Field offset: 0x68
	[SerializeField]
	private TMP_Text lockArtifactsText; //Field offset: 0x70
	[Header("Simple State")]
	[SerializeField]
	private GameObject simpleState; //Field offset: 0x78
	[SerializeField]
	private GameObject visibleArtifactsSimpleState; //Field offset: 0x80
	[SerializeField]
	private CardSkillsPanel simpleSkillsPanel; //Field offset: 0x88
	[SerializeField]
	private SetsInfo simpleSetsInfo; //Field offset: 0x90
	[Header("Simple With Artifacts State")]
	[SerializeField]
	private GameObject simpleWithArtifactsState; //Field offset: 0x98
	[SerializeField]
	private CardSkillsPanel simpleWithArtifactsSkillsPanel; //Field offset: 0xA0
	[SerializeField]
	private ItemSlotsPanel simpleWithArtifactsItemSlotsPanel; //Field offset: 0xA8
	private IFeatureCardAbilityUpgrade _featureCardAbilityUpgrade; //Field offset: 0xB0
	private IFeatureRank _featureRank; //Field offset: 0xB8
	private IDeckCard _deckCard; //Field offset: 0xC0
	private CardInfoViewMode _viewMode; //Field offset: 0xC8
	private IRankLock _lockArtifactsRank; //Field offset: 0xD0

	public bool IsAutoEquipments
	{
		 get { } //Length: 256
	}

	public InfoBlock() { }

	public bool get_IsAutoEquipments() { }

	public void OnArtifactsLockedButtonClicked() { }

	private void OnItemTap(ItemSlot slot) { }

	public void Refresh() { }

	public virtual void ResetElement() { }

	public void Setup(IDeckCard deckCard, CardInfoViewMode viewMode) { }

	private void SimpleState() { }

	private void SimpleWithArtifactsStateState() { }

	public void UpdateAutoEquip() { }

	private void UpdateUpgradeSkillsButton() { }

	public void UpdateUpgradeSkillsNotification() { }

	private void UpgradeState() { }

}

