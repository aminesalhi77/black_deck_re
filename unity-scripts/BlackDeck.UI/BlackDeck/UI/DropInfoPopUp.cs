using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class DropInfoPopUp : DropInfoTextPopUp
{
	[Space]
	[SerializeField]
	private TMP_Text ranksText;

	[SerializeField]
	private DownloadImage setIcon;

	[SerializeField]
	private TMP_Text setNameText;

	[SerializeField]
	private Transform itemsRoot;

	[SerializeField]
	private string ranksFormatString;

	[SerializeField]
	private float normalWidth;

	[SerializeField]
	private float minimumWidth;

	private IFeaturePreBattleWindows _featurePreBattleWindows;

	private readonly List<DropItem> _items;

	public void Setup(List<IDataModelEquipment> equipments, int id, RectTransform rect)
	{
	}

	public void Setup(List<IDataModelEquipment> equipments, string title, EquipmentSlot slot, RectTransform rect)
	{
	}

	protected override void ResetWindow()
	{
	}
}
