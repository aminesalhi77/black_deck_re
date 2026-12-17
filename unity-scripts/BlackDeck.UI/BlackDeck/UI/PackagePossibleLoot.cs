using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class PackagePossibleLoot : GameItem
{
	[SerializeField]
	private GameObject equipmentState;

	[SerializeField]
	private GameObject textState;

	[SerializeField]
	private TMP_Text text;

	[SerializeField]
	private DownloadImage equipmentIcon;

	[SerializeField]
	private Image equipmentBorder;

	[SerializeField]
	private Image equipmentBackground;

	[SerializeField]
	private HorizontalLayoutGroup horizontalLayoutGroup;

	[SerializeField]
	private RectTransform iconRect;

	[SerializeField]
	private RectTransform textRect;

	private IFeatureEquipmentCollection _featureEquipmentCollection;

	private bool isGameItem;

	private IConfigSetEquipment _setEquipmentConfig;

	public override void OnCreate()
	{
	}

	public override void SetGameItem(IDataModelItem inItem, string text = "")
	{
	}

	public void SetEquipments(string setId, int minRank, int maxRank)
	{
	}

	public override void ShowInfo(ConfigEnums.CardInfoPage page = ConfigEnums.CardInfoPage.None)
	{
	}

	public override void ResetElement()
	{
	}
}
