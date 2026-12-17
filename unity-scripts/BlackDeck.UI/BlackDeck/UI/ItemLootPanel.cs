using UnityEngine;

namespace BlackDeck.UI;

public class ItemLootPanel : PoolElement
{
	[SerializeField]
	protected GameItem gameItem;

	[SerializeField]
	private CardSkinItem cardSkinItem;

	[SerializeField]
	private GameObject gameItemState;

	[SerializeField]
	private GameObject cardSkinItemState;

	[SerializeField]
	protected ParticleSystem particleSystem;

	private IFeatureCardSkins _featureCardSkins;

	private IDataModelItem _lootItem;

	public override void OnCreate()
	{
	}

	public void Setup(IDataModelItem lootItem, ParticleSystem.MinMaxGradient color)
	{
	}

	public void UpdateItem(IDataModelItem lootItem)
	{
	}

	public override void ResetElement()
	{
	}

	public void OnCardSkinInfoClick()
	{
	}

	private void ResetParticleSystem()
	{
	}

	private void ShowCardSkinTooltip(IConfigCardSkin cardSkinConfig)
	{
	}
}
