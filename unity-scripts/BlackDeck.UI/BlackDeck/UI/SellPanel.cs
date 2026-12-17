using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class SellPanel : BaseElement
{
	[CompilerGenerated]
	private static Action<SellPanel> m_OnCancel;

	[CompilerGenerated]
	private static Action<SellPanel> m_OnSell;

	[CompilerGenerated]
	private static Action<SellPanel> m_OnSelectAll;

	[CompilerGenerated]
	private static Action<SellPanel> m_OnDeselectAll;

	[SerializeField]
	private DefaultButton selectAllButton;

	[SerializeField]
	private DefaultButton deselectAllButton;

	[SerializeField]
	private CanvasGroup selectAllCanvasGroup;

	[SerializeField]
	private CanvasGroup deselectAllCanvasGroup;

	[Space]
	[SerializeField]
	private SwapStateButton sellButton;

	[SerializeField]
	private TMP_Text countText;

	[SerializeField]
	private TMP_Text coinsText;

	[SerializeField]
	private string coinsFormatString;

	private float _allButtonAlpha;

	private int _filtredCount;

	private IFeatureEquipmentCollection _featureEquipmentCollection;

	private List<IDataModelEquipment> _items;

	public List<IDataModelEquipment> Items => null;

	public static event Action<SellPanel> OnCancel
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public static event Action<SellPanel> OnSell
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public static event Action<SellPanel> OnSelectAll
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public static event Action<SellPanel> OnDeselectAll
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public void Setup(SellPanel otherSellPanel = null)
	{
	}

	public override void ResetElement()
	{
	}

	public void SetCheckItem(IDataModelEquipment item, bool isCheck)
	{
	}

	public void SelectAllItems(List<IDataModelEquipment> items)
	{
	}

	public void DeselectAllItems()
	{
	}

	public void UpdateFiltredCount(int count)
	{
	}

	public void SelectAllTap()
	{
	}

	public void DeselectAllTap()
	{
	}

	public void OnCancelTap()
	{
	}

	public void OnSellTap()
	{
	}

	private void CheckAllButtons()
	{
	}

	private void ChangeAllButtonState(CanvasGroup canvasGroup, DefaultButton button, bool isEnable)
	{
	}

	private void UpdateItems()
	{
	}
}
