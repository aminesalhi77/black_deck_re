using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace BlackDeck.UI;

public class SetItemSlot : PoolElement
{
	[CompilerGenerated]
	private static Action<SetItemSlot> m_OnItemTap;

	[SerializeField]
	private GameObject normalState;

	[SerializeField]
	private GameObject emptyState;

	[SerializeField]
	private GameObject selectState;

	[SerializeField]
	private GameObject newState;

	[SerializeField]
	private GameObject checkState;

	[SerializeField]
	private DefaultButton button;

	[SerializeField]
	private ArtifactCard artifactCard;

	private IFeatureEquipmentCollection _featureEquipmentCollection;

	private IDataModelEquipment _dataEquipment;

	private bool _isNew;

	private bool _isSelectStateInit;

	private bool _isSoftFilterStateInit;

	private bool _isSelectState;

	private bool _isSoftFilterState;

	private bool _isCheckStateInit;

	private bool _isCheckState;

	public IDataModelEquipment DataEquipment => null;

	public bool IsNew => false;

	public bool IsEmpty => false;

	public bool IsSelectState => false;

	public bool IsSoftFilterState => false;

	public bool IsCheckState => false;

	public static event Action<SetItemSlot> OnItemTap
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

	public void Setup(IDataModelEquipment dataEquipment)
	{
	}

	public override void ResetElement()
	{
	}

	public void UpdateInfo()
	{
	}

	public void SetSelectState(bool isSelectState)
	{
	}

	public void SetSoftFilterState(bool isSoftFilterState)
	{
	}

	public void SetCheckState(bool isCheckState)
	{
	}

	public void OnTap()
	{
	}

	private void SetNewState(bool isNewState)
	{
	}

	private void OnRemovedNewBadgeChanged(IDataModelEquipment dataEquipment)
	{
	}
}
