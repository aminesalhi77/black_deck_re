namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class LootPanel : BaseElement
{
	[SerializeField]
	protected EffectScroll lootScrollRect; //Field offset: 0x30
	[SerializeField]
	protected GameObject noLootPanel; //Field offset: 0x38
	private readonly List<LootItem> _lootItems; //Field offset: 0x40
	private readonly List<AdButton> _adRewardItems; //Field offset: 0x48
	private bool _isScroll; //Field offset: 0x50
	private IFeatureRank _featureRank; //Field offset: 0x58

	public LootPanel() { }

	public void AddAdRewards(IReadOnlyList<IDataModelItem> reward, float timeScale, float startTime = 0.45) { }

	public void Hide() { }

	private void OnStartAnimation(int index) { }

	public void RemoveAdReward() { }

	public virtual void ResetElement() { }

	public void SetDisabledState(bool isDisabledState) { }

	public void SetNoReward(bool isNoReward) { }

	public void Setup(IReadOnlyList<IDataModelItem> loot, bool isShowPackage = false) { }

	public void ShowInstantly() { }

	public void StartAnimation(float timeScale, float startTime = 0.45) { }

	private void UpdateScroll() { }

}

