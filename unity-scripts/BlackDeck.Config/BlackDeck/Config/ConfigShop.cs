using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "ConfigShop", menuName = "ScriptableObject/Shop/ConfigShop")]
public class ConfigShop : BaseConfig, IConfigShop
{
	[SerializeField]
	[FromCsv("ShopId")]
	private string shopId;

	[SerializeField]
	[FromCsv("ShopBackground")]
	private string background;

	[FromCsv("ShopBanner")]
	[SerializeField]
	private string banner;

	[SerializeField]
	[FromCsv("ShopIcon")]
	private string icon;

	[SerializeField]
	private List<ConfigEnums.ResourceType> topPanelResources;

	[SerializeField]
	[FromCsv("ShopRefreshTime")]
	private int refreshTime;

	[SerializeField]
	private List<ShopPackConfig> products;

	[SerializeField]
	private bool isFindButtonEnabled;

	[SerializeField]
	private string findButtonIcon;

	[SerializeField]
	private ConfigEnums.ResourceType findButtonResourceType;

	[Space]
	[SerializeField]
	public bool isAutoUpdateFromCSV;

	public string Id => null;

	public string Background => null;

	public string Banner => null;

	public string Icon => null;

	public int RefreshTime => 0;

	public IReadOnlyList<IConfigShopPack> Packs => null;

	public IReadOnlyList<ConfigEnums.ResourceType> TopPanelResources => null;

	public bool IsFindButtonEnabled => false;

	public string FindButtonIcon => null;

	public ConfigEnums.ResourceType FindButtonResourceType => ConfigEnums.ResourceType.Experience;
}
