using UnityEngine;

namespace BlackDeck.UI;

public class ShopElementItem : PoolElement
{
	[SerializeField]
	private DownloadImage packImage;

	[SerializeField]
	private GameItem packItem;

	[SerializeField]
	private CardSkinItem cardSkinItem;

	[SerializeField]
	private GameObject packImageState;

	[SerializeField]
	private GameObject packItemState;

	[SerializeField]
	private GameObject cardSkinState;

	[SerializeField]
	private CanvasGroup canvasGroup;

	private IFeatureShopPacks _featureShopPacks;

	private IFeatureCardSkins _featureCardSkins;

	private string _packId;

	private IDataModelItem _lootItem;

	public CanvasGroup CanvasGroup => null;

	public string SpriteName { get; private set; }

	public override void OnCreate()
	{
	}

	public void SetupPackage(string packId)
	{
	}

	public void SetupLoot(IDataModelItem lootItem)
	{
	}

	public void SetupClone(ShopElementItem clone)
	{
	}

	public override void ResetElement()
	{
	}
}
