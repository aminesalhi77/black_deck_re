using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

namespace BlackDeck.UI;

public class ItemSlotsPanel : BaseElement
{
	[Serializable]
	public class Slot
	{
		public EquipmentSlot slot;

		public ItemSlot itemSlot;
	}

	[SerializeField]
	private Slot[] slots;

	[SerializeField]
	private SetsInfo setsInfo;

	[SerializeField]
	private GameObject autoEquipBlockState;

	[SerializeField]
	private GameObject autoEquipState;

	[SerializeField]
	private GameObject autoEquipUndoState;

	[SerializeField]
	private GameObject autoEquipNotificationState;

	[SerializeField]
	private GameObject unEquipAllButton;

	[SerializeField]
	private RectTransform autoEquipRect;

	[SerializeField]
	private RectTransform emptyAnimationStart;

	[SerializeField]
	private RectTransform emptyAnimationEnd;

	[SerializeField]
	private RectTransform setsContentRectTransform;

	[SerializeField]
	private float setsContentRight;

	private IFeatureEquipmentCollection _featureEquipmentCollection;

	private IFeatureRank _featureRank;

	private IDeckCard _deckCard;

	private bool _isArtifactsLocked;

	private bool _isEmptyTapped;

	private Dictionary<ItemSlot, EquipmentSlot> _slotByItemCache;

	private IReadOnlyList<IDataModelEquipment> _autoEquipments;

	private bool _isCanAutoEquipBest;

	private readonly List<(string, List<ItemSlot>)> _setsAnimation;

	private Sequence _setsAnimationSequence;

	private int _setsAnimationIndex;

	private bool _isSetupSetsInfo;

	private bool _isAutoEquipBlockState;

	private bool _isAutoEquipAnimation;

	private UniTask _task;

	public const float SetsAnimationDelay = 2f;

	public const float SetsAnimationLongDelay = 5f;

	public IReadOnlyList<Slot> Slots => null;

	public bool IsAutoEquipAnimation => false;

	public override void OnCreate()
	{
	}

	public void Setup(IDeckCard cardData, bool isArtifactsLocked, bool isEmptyTapped)
	{
	}

	public override void ResetElement()
	{
	}

	public EquipmentSlot GetSlotByItem(ItemSlot itemSlot)
	{
		return EquipmentSlot.None;
	}

	public void SetSelectSlot(EquipmentSlot selectSlot)
	{
	}

	public void UpdateSlots()
	{
	}

	public void UpdateAutoEquip()
	{
	}

	public void StartAnimationAutoEquip(IReadOnlyList<IDataModelEquipment> autoEquipments)
	{
	}

	public void EndAnimationAutoEquip()
	{
	}

	public void OnAutoEquipTap()
	{
	}

	public void OnAutoEquipUndoTap()
	{
	}

	public void UnEquipAllTap()
	{
	}

	private void StartSetsAnimation()
	{
	}

	private void ProgressSetsAnimation()
	{
	}

	private void ResetSetsAnimation()
	{
	}
}
