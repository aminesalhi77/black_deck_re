namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class ItemLootPanel : PoolElement
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass8_0
	{
		[Nullable(0)]
		public ItemLootPanel <>4__this; //Field offset: 0x10
		[Nullable(0)]
		public IConfigCardSkin cardSkinConfig; //Field offset: 0x18

		public <>c__DisplayClass8_0() { }

		internal void <Setup>b__0() { }

	}

	[SerializeField]
	protected GameItem gameItem; //Field offset: 0x50
	[SerializeField]
	private CardSkinItem cardSkinItem; //Field offset: 0x58
	[SerializeField]
	private GameObject gameItemState; //Field offset: 0x60
	[SerializeField]
	private GameObject cardSkinItemState; //Field offset: 0x68
	[SerializeField]
	protected ParticleSystem particleSystem; //Field offset: 0x70
	private IFeatureCardSkins _featureCardSkins; //Field offset: 0x78
	private IDataModelItem _lootItem; //Field offset: 0x80

	public ItemLootPanel() { }

	public void OnCardSkinInfoClick() { }

	public virtual void OnCreate() { }

	public virtual void ResetElement() { }

	private void ResetParticleSystem() { }

	public void Setup(IDataModelItem lootItem, MinMaxGradient color) { }

	private void ShowCardSkinTooltip(IConfigCardSkin cardSkinConfig) { }

	public void UpdateItem(IDataModelItem lootItem) { }

}

