namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class MarketSlotElement : ScaleElement
{
	[NullableContext(0)]
	private enum MarketState
	{
		Open = 0,
		Purchased = 1,
		CanUnlock = 2,
		Close = 3,
	}

	[NullableContext(0)]
	private struct MarketStates
	{
		public MarketState State; //Field offset: 0x0
		[Nullable(1)]
		public GameObject Root; //Field offset: 0x8

	}

	[NullableContext(0)]
	private enum RewardType
	{
		Resource = 0,
		Card = 1,
		Equipment = 2,
	}

	[SerializeField]
	[Space]
	private Transform lootRoot; //Field offset: 0x68
	[SerializeField]
	[Space]
	private List<MarketStates> states; //Field offset: 0x70
	[SerializeField]
	[Space]
	private TMP_Text buyButtonText; //Field offset: 0x78
	[SerializeField]
	private TMP_Text unlockButtonText; //Field offset: 0x80
	[SerializeField]
	[Space]
	private GameObject soloInfo; //Field offset: 0x88
	[SerializeField]
	private GameObject doubleInfo; //Field offset: 0x90
	[SerializeField]
	[Space]
	private TMP_Text slotName; //Field offset: 0x98
	[SerializeField]
	private TMP_Text doubleSlotName; //Field offset: 0xA0
	[SerializeField]
	private RarityLabelPanel rarityLabelPanel; //Field offset: 0xA8
	private LootItem _loot; //Field offset: 0xB0
	private IFeatureMarket _featureMarket; //Field offset: 0xB8
	private int _id; //Field offset: 0xC0
	private MarketState _states; //Field offset: 0xC4
	private UniTask _purchaseTask; //Field offset: 0xC8

	public MarketSlotElement() { }

	[CompilerGenerated]
	private void <UnlockSlot>b__21_0() { }

	private void CheckState() { }

	public void OnBuyButtonClick() { }

	private void OnSlotPurchased(int id) { }

	public virtual void ResetElement() { }

	public void ResourceCountChanged() { }

	public void RewardInfoClick() { }

	public void Setup(int id, IFeatureMarket featureMarket) { }

	public void UnlockSlot() { }

	public void UpdateLoot() { }

	private void UpdateState() { }

}

