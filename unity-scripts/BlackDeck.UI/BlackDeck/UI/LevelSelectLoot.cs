using System;
using System.Collections.Generic;
using Coffee.UIEffects;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class LevelSelectLoot : PoolElement
{
	[SerializeField]
	private GameObject gameItemState;

	[SerializeField]
	private GameItem gameItem;

	[SerializeField]
	[Space]
	private GameObject setEquipmentState;

	[SerializeField]
	private RectTransform setEquipmentRect;

	[SerializeField]
	private DownloadImage setEquipmentIcon;

	[SerializeField]
	private Image setEquipmentBorder;

	[SerializeField]
	private Image setEquipmentBackground;

	[SerializeField]
	[Space]
	private GameObject customState;

	[SerializeField]
	private RectTransform customRect;

	[SerializeField]
	private DownloadImage customIcon;

	[SerializeField]
	private RectTransform customIconRect;

	[SerializeField]
	private StaticButton customIconButton;

	[SerializeField]
	private TMP_Text customIconText;

	[SerializeField]
	private GameObject customIconTextState;

	[SerializeField]
	private GameObject customSetState;

	[SerializeField]
	private Image customSetFrame;

	[SerializeField]
	private DownloadImage customSetIcon;

	[SerializeField]
	private Image customShadowImage;

	[SerializeField]
	private UIShadow customIconShadow;

	[SerializeField]
	[Space]
	private Image limitImage;

	[SerializeField]
	private TMP_Text titleText;

	[SerializeField]
	private GameObject titleTextState;

	[SerializeField]
	[Space]
	private float space;

	[SerializeField]
	private bool disableTextSize;

	private Action _action;

	private IFeaturePossibleLoot _featurePossibleLoot;

	public RectTransform CustomIconRect => null;

	public override void OnCreate()
	{
	}

	public void OnButtonClick()
	{
	}

	public void SetupGameItem(IDataModelItem item, string text = null)
	{
	}

	public void SetupSetEquipment(IDataModelEquipment equipment, string text = null)
	{
	}

	public void SetupCustom(string spriteName, Action action, string iconText = null, Color? frameColor = null, bool buttonEnable = true)
	{
	}

	public void SetupCampaignEquipments(List<IDataModelItem> items, int stageId)
	{
	}

	public void SetupDungeonEquipments(List<IDataModelItem> items, string spriteName, string dungeonId, int level = -1)
	{
	}

	public void SetupDungeonFragments(IDataModelItem packageItem)
	{
	}

	public void EnableLimitImage(bool isEnable)
	{
	}

	public override void ResetElement()
	{
	}

	public void OnTap()
	{
	}

	private void SetTitleText(string text)
	{
	}

	private void UpdateWidth()
	{
	}

	private float AddWidth(float width, float addValue)
	{
		return 0f;
	}
}
