using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class ArtifactsWindow : BaseWindow
{
	[CompilerGenerated]
	private sealed class _003COnAfterOpen_003Ed__67 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003COnAfterOpen_003Ed__67(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}
	}

	[Header("Unique")]
	[SerializeField]
	private ScrollRect scrollRect;

	[SerializeField]
	private SlotDynamicGrid slotDynamicGrid;

	[SerializeField]
	private CardTitlePanel cardTitlePanel;

	[SerializeField]
	private ArtifactsBlock artifactsBlock;

	[SerializeField]
	private SellPanel sellPanel;

	[SerializeField]
	private DownloadImage cardIcon;

	[SerializeField]
	private PanelCardRarity panelCardRarity;

	[SerializeField]
	[Space]
	private ArtifactInfo leftInfo;

	[SerializeField]
	private ArtifactInfo rightInfo;

	[SerializeField]
	private GameObject artifactsBlockState;

	[SerializeField]
	private GameObject sellState;

	[SerializeField]
	private GameObject leftInfoState;

	[SerializeField]
	private GameObject rightInfoState;

	[SerializeField]
	private GameObject emptyState;

	[SerializeField]
	private GameObject setsNotificationState;

	[SerializeField]
	private GameObject accessoriesNotificationState;

	[SerializeField]
	private GameObject accessoriesNormalState;

	[SerializeField]
	private GameObject accessoriesDisabledState;

	[SerializeField]
	[Space]
	private TabsPanel tabsPanel;

	[SerializeField]
	private TMP_Text storageTitleText;

	[SerializeField]
	private TMP_Text countText;

	[SerializeField]
	private TMP_Text emptyText;

	[SerializeField]
	private TMP_Text accessoriesDisabledText;

	[SerializeField]
	private GameObject emptySlotState;

	[SerializeField]
	private SetItemSlot emptySlot;

	[SerializeField]
	private RectTransform setsRoot;

	[SerializeField]
	private RectTransform accessoriesTabTransform;

	[Space]
	[SerializeField]
	private GameObject topArrowState;

	[SerializeField]
	private GameObject bottomArrowState;

	[Space]
	[SerializeField]
	private SwapStateButton sellButton;

	[SerializeField]
	private FilterStateButton filterStateButton;

	[SerializeField]
	private FilterArtifactPopUp filterArtifactPopUp;

	[Space]
	[SerializeField]
	private string countFormatString;

	[SerializeField]
	private int setsTabIndex;

	[SerializeField]
	private int accessoriesTabIndex;

	private IFeatureEquipmentCollection _featureEquipmentCollection;

	private IFeatureCardCollection _featureCardCollection;

	private IFeatureRank _featureRank;

	private IDeckCard _deckCard;

	private IDataModelEquipment _selectLeftEquipment;

	private IDataModelEquipment _selectRightEquipment;

	private bool _isInitSelectLeftEquipment;

	private bool _isInitSelectRightEquipment;

	private readonly List<SetTitle> _setTitles;

	private readonly List<SetContent> _setContents;

	private readonly List<IDataModelEquipment> _equipments;

	private readonly Dictionary<string, bool> _openStates;

	private bool _isOpenAllInit;

	private bool _isOpenAll;

	private FilterArtifactPopUp.FilterSetsSlot _filterSetsSlot;

	private FilterArtifactPopUp.FilterAccessoriesSlot _filterAccessoriesSlot;

	private FilterArtifactPopUp.FilterArtifactType _filterArtifactType;

	private ConfigEnums.FractionType _filterFraction;

	private int _filterRank;

	private EquipmentSlot _softFilterSlot;

	private bool _isSellMode;

	private IRankLock _lockAccessoriesRank;

	private bool _isDirtyRefreshInfo;

	private bool _isDirtyUpdateSets;

	private bool _isDirtyUpdateSetsFullRefresh;

	private Comparer<IDataModelEquipment>? _equipmentComparer;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public override void OnCreate()
	{
	}

	public void Setup(IDeckCard deckCard, ItemSlot itemSlot)
	{
	}

	protected override void ResetWindow()
	{
	}

	protected override void AfterOpen()
	{
	}

	[IteratorStateMachine(typeof(_003COnAfterOpen_003Ed__67))]
	private IEnumerator OnAfterOpen()
	{
		return null;
	}

	public override void OnVisible()
	{
	}

	protected override void AfterClose()
	{
	}

	public void OnSetIsAllOpen(bool isOpen)
	{
	}

	public void OnSellTap()
	{
	}

	public void OnFilterTap()
	{
	}

	public void OnAccessoriesDisabledTap()
	{
	}

	public void OnTotalStatInfoShow()
	{
	}

	private void SetSellMode(bool isSellMode)
	{
	}

	private void OnCancelSell(SellPanel sellPanel)
	{
	}

	private void OnSelectAll(SellPanel sellPanel)
	{
	}

	private void OnDeselectAll(SellPanel sellPanel)
	{
	}

	private void OnSell(SellPanel sellPanel)
	{
	}

	private void OnSellEquipments()
	{
	}

	private void ClearCheckItems()
	{
	}

	private void ClearSets(bool isFullRefresh)
	{
	}

	private void TryUpdateSets(bool isFullRefresh)
	{
	}

	private void UpdateSets(bool isFullRefresh)
	{
	}

	private void CreateSets(bool isFullRefresh)
	{
	}

	private void CreateAccessories(bool isFullRefresh)
	{
	}

	private void UpdateEmptyState()
	{
	}

	private void RefreshElementsState()
	{
	}

	private SetTitle AddSet(IReadOnlyCollection<IDataModelEquipment> equipments, IConfigSetEquipment set, bool isFullRefresh)
	{
		return null;
	}

	private bool CheckEquipment(IDataModelEquipment equipment, IConfigSetEquipment set)
	{
		return false;
	}

	private void OnItemTap(ItemSlot slot)
	{
	}

	private void ResetSoftFilter()
	{
	}

	private void OnEmptySlotTap(ItemSlot slot, bool isPressed)
	{
	}

	private void OnSetItemTap(SetItemSlot slot)
	{
	}

	private void SelectLeftEquipment(IDataModelEquipment dataEquipment)
	{
	}

	private void SelectRightEquipment(IDataModelEquipment dataEquipment)
	{
	}

	private void OnCloseInfo(ArtifactInfo artifactInfo)
	{
	}

	private void OnEquipUnEquipEquipmentChanged([ItemCanBeNull] IReadOnlyList<IDataModelEquipment> equip, [ItemCanBeNull] IReadOnlyList<IDataModelEquipment> unEquip, string cardId, bool isDestroy, ConfigEnums.EquipUnEquipEquipmentEventSource source)
	{
	}

	private void UpdateArrows()
	{
	}

	private void OnSetTitleOpenChanged(SetTitle setTitle)
	{
	}

	private void UpdateCount(int forceCount = -1)
	{
	}

	private void UpdateFiltredEquipmentCount()
	{
	}

	private void OnTabSelectedTab(TabInfo tabInfo)
	{
	}

	private void OnFilterChanged()
	{
	}

	private void SetupFilterButton(bool isReset = false)
	{
	}

	private void OnFilterPopUpClose()
	{
	}

	private void OnRemovedNewBadgeChanged(IDataModelEquipment dataEquipment)
	{
	}

	private void UpdateNotifications()
	{
	}

	private void Refresh()
	{
	}

	private void TryRefreshInfo()
	{
	}

	private void RefreshInfo()
	{
	}

	private void SelectEquipment(IDataModelEquipment equipment)
	{
	}

	private SetItemSlot FindItemSlot(IDataModelEquipment equipment)
	{
		return null;
	}

	private SlotDynamicElement FindSlotElement(IDataModelEquipment equipment)
	{
		return null;
	}

	private void ScrollTo(SlotDynamicElement element)
	{
	}

	private void OnCardDestroyed(string id)
	{
	}

	private void LateUpdate()
	{
	}
}
