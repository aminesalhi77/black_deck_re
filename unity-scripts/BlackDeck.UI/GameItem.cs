using System.Collections.Generic;
using BlackDeck;
using BlackDeck.Data;
using BlackDeck.UI;
using TMPro;
using UnityEngine;

public class GameItem : PoolElement
{
	[SerializeField]
	protected TextMeshProUGUI valueText;

	[SerializeField]
	protected DownloadImage iconImage;

	[Space]
	[SerializeField]
	protected RectTransform resourceRect;

	[SerializeField]
	protected RectTransform mainRect;

	[SerializeField]
	protected GameObject godsShardState;

	[Space]
	[SerializeField]
	protected CardFakeUI cardFakeUI;

	[SerializeField]
	[Space]
	protected List<GameObject> premiumFX;

	[SerializeField]
	private bool isShadow;

	protected ConfigEnums.ResourceType? CachedResType;

	protected IConfigCard Card;

	protected IDataModelEquipment Equipment;

	protected IConfigCard CardShard;

	protected IConfigCard CardShardGods;

	protected IConfigCardSkin CardSkin;

	protected ArtifactCard EquipmentView;

	protected CardSkinItem CardSkinView;

	private IFeatureCardCollection _featureCardCollection;

	private IFeatureLiveOps _featureLiveOps;

	private IFeatureFragmentSummon _featureFragmentSummon;

	private IFeatureGods _featureGods;

	private IFeatureTrophyRoad _featureTrophyRoad;

	private IFeatureSeason _featureSeason;

	private IFeatureBattlePass _featureBattlePass;

	protected IFeatureCardSkins FeatureCardSkins;

	private DataFeatureResources _dataFeatureResources;

	private ILootPackage _lootPackage;

	private CardShard _cardShardView;

	private Vector2 _resourceSize;

	private Vector2 _cardSize;

	private Vector2 _cardSkinSize;

	private bool _isGodsShardStateNotNull;

	public IDataModelItem Item { get; protected set; }

	public bool IsShowText { get; private set; }

	public bool IsPremiumFX
	{
		set
		{
		}
	}

	public override void OnCreate()
	{
	}

	public virtual void SetGameItem(IDataModelItem inItem, string text = "")
	{
	}

	protected virtual string GetCardSkinItemPoolTag()
	{
		return null;
	}

	protected void SetSize(Vector2 size)
	{
	}

	private void SetResourceSize()
	{
	}

	private void SetCardSize()
	{
	}

	private void SetCardSkinSize()
	{
	}

	internal void ShowPremiumFx()
	{
	}

	public void ShowText(bool show)
	{
	}

	public virtual void ShowInfo(ConfigEnums.CardInfoPage page = ConfigEnums.CardInfoPage.None)
	{
	}

	public void ShowInfo()
	{
	}

	public void ShowReceivedLootInfo()
	{
	}

	public void ShowPossibleLootInfo()
	{
	}

	public virtual void Show()
	{
	}

	public virtual void Hide()
	{
	}

	public override void ResetElement()
	{
	}
}
